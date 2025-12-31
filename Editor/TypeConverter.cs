using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

namespace DataToScriptableObject.Editor
{
    public static class TypeConverter
    {
        public static object ConvertValue(string value, Type targetType)
        {
            if (string.IsNullOrEmpty(value))
                return GetDefaultValue(targetType);

            try
            {
                // Handle nullable types
                Type underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

                // Basic types
                if (underlyingType == typeof(string))
                    return value;

                if (underlyingType == typeof(int))
                    return int.Parse(value);

                if (underlyingType == typeof(float))
                    return float.Parse(value, CultureInfo.InvariantCulture);

                if (underlyingType == typeof(double))
                    return double.Parse(value, CultureInfo.InvariantCulture);

                if (underlyingType == typeof(bool))
                    return ParseBool(value);

                if (underlyingType == typeof(long))
                    return long.Parse(value);

                // Unity types
                if (underlyingType == typeof(Vector2))
                    return ParseVector2(value);

                if (underlyingType == typeof(Vector3))
                    return ParseVector3(value);

                if (underlyingType == typeof(Vector4))
                    return ParseVector4(value);

                if (underlyingType == typeof(Color))
                    return ParseColor(value);

                if (underlyingType == typeof(Quaternion))
                    return ParseQuaternion(value);

                // Enum
                if (underlyingType.IsEnum)
                    return Enum.Parse(underlyingType, value, true);

                // Arrays and Lists
                if (underlyingType.IsArray)
                    return ParseArray(value, underlyingType);

                if (underlyingType.IsGenericType && underlyingType.GetGenericTypeDefinition() == typeof(List<>))
                    return ParseList(value, underlyingType);

                Debug.LogWarning($"Unsupported type: {targetType.Name}");
                return GetDefaultValue(targetType);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to convert '{value}' to {targetType.Name}: {e.Message}");
                return GetDefaultValue(targetType);
            }
        }

        private static bool ParseBool(string value)
        {
            value = value.ToLower().Trim();
            return value == "true" || value == "1" || value == "yes" || value == "y";
        }

        private static Vector2 ParseVector2(string value)
        {
            var parts = value.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                float x = float.Parse(parts[0].Trim(), CultureInfo.InvariantCulture);
                float y = float.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
                return new Vector2(x, y);
            }
            return Vector2.zero;
        }

        private static Vector3 ParseVector3(string value)
        {
            var parts = value.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3)
            {
                float x = float.Parse(parts[0].Trim(), CultureInfo.InvariantCulture);
                float y = float.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
                float z = float.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
                return new Vector3(x, y, z);
            }
            return Vector3.zero;
        }

        private static Vector4 ParseVector4(string value)
        {
            var parts = value.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 4)
            {
                float x = float.Parse(parts[0].Trim(), CultureInfo.InvariantCulture);
                float y = float.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
                float z = float.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
                float w = float.Parse(parts[3].Trim(), CultureInfo.InvariantCulture);
                return new Vector4(x, y, z, w);
            }
            return Vector4.zero;
        }

        private static Color ParseColor(string value)
        {
            // Try hex color first
            if (value.StartsWith("#"))
            {
                if (ColorUtility.TryParseHtmlString(value, out Color color))
                    return color;
            }

            // Try RGBA format: "r,g,b,a" or "r,g,b"
            var parts = value.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3)
            {
                float r = float.Parse(parts[0].Trim(), CultureInfo.InvariantCulture);
                float g = float.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
                float b = float.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
                float a = parts.Length >= 4 ? float.Parse(parts[3].Trim(), CultureInfo.InvariantCulture) : 1f;
                return new Color(r, g, b, a);
            }

            return Color.white;
        }

        private static Quaternion ParseQuaternion(string value)
        {
            var parts = value.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 4)
            {
                float x = float.Parse(parts[0].Trim(), CultureInfo.InvariantCulture);
                float y = float.Parse(parts[1].Trim(), CultureInfo.InvariantCulture);
                float z = float.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
                float w = float.Parse(parts[3].Trim(), CultureInfo.InvariantCulture);
                return new Quaternion(x, y, z, w);
            }
            return Quaternion.identity;
        }

        private static object ParseArray(string value, Type arrayType)
        {
            Type elementType = arrayType.GetElementType();
            var parts = value.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);

            Array array = Array.CreateInstance(elementType, parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                array.SetValue(ConvertValue(parts[i].Trim(), elementType), i);
            }
            return array;
        }

        private static object ParseList(string value, Type listType)
        {
            Type elementType = listType.GetGenericArguments()[0];
            var parts = value.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);

            IList list = (IList)Activator.CreateInstance(listType);
            foreach (var part in parts)
            {
                list.Add(ConvertValue(part.Trim(), elementType));
            }
            return list;
        }

        private static object GetDefaultValue(Type type)
        {
            if (type.IsValueType)
                return Activator.CreateInstance(type);
            return null;
        }
    }
}
