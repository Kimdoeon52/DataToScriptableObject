using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DataToScriptableObject.Editor
{
    public enum GenerationMode
    {
        IndividualAssets,
        SingleListAsset
    }

    public static class ScriptableObjectGenerator
    {
        public static void GenerateFromCSV(string csvPath, Type scriptableObjectType, string outputPath, GenerationMode mode)
        {
            var csvData = CSVParser.ParseCSV(csvPath);
            if (csvData == null || csvData.Rows.Count == 0)
            {
                Debug.LogError("No data to process");
                return;
            }

            if (mode == GenerationMode.IndividualAssets)
            {
                GenerateIndividualAssets(csvData, scriptableObjectType, outputPath);
            }
            else
            {
                GenerateSingleListAsset(csvData, scriptableObjectType, outputPath);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"ScriptableObject generation completed! Mode: {mode}");
        }

        private static void GenerateIndividualAssets(CSVParser.CSVData csvData, Type scriptableObjectType, string outputPath)
        {
            if (!Directory.Exists(outputPath))
            {
                Directory.CreateDirectory(outputPath);
            }

            int successCount = 0;
            for (int i = 0; i < csvData.Rows.Count; i++)
            {
                var row = csvData.Rows[i];
                var instance = ScriptableObject.CreateInstance(scriptableObjectType);

                if (PopulateScriptableObject(instance, row))
                {
                    string assetName = GetAssetName(row, scriptableObjectType.Name, i);
                    string assetPath = Path.Combine(outputPath, $"{assetName}.asset");
                    assetPath = AssetDatabase.GenerateUniqueAssetPath(assetPath);

                    AssetDatabase.CreateAsset(instance, assetPath);
                    successCount++;
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(instance);
                }
            }

            Debug.Log($"Created {successCount} individual ScriptableObject assets");
        }

        private static void GenerateSingleListAsset(CSVParser.CSVData csvData, Type scriptableObjectType, string outputPath)
        {
            // Create a wrapper ScriptableObject that contains a list
            Type listWrapperType = CreateListWrapperType(scriptableObjectType);
            if (listWrapperType == null)
            {
                Debug.LogError("Failed to create list wrapper. Please create a ScriptableObject with a List field manually.");
                return;
            }

            var wrapperInstance = ScriptableObject.CreateInstance(listWrapperType);
            var listField = listWrapperType.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(f => f.FieldType.IsGenericType &&
                                     f.FieldType.GetGenericTypeDefinition() == typeof(List<>));

            if (listField == null)
            {
                Debug.LogError($"No List field found in {listWrapperType.Name}");
                return;
            }

            IList list = (IList)Activator.CreateInstance(listField.FieldType);

            foreach (var row in csvData.Rows)
            {
                var instance = ScriptableObject.CreateInstance(scriptableObjectType);
                if (PopulateScriptableObject(instance, row))
                {
                    list.Add(instance);
                }
            }

            listField.SetValue(wrapperInstance, list);

            if (!Directory.Exists(outputPath))
            {
                Directory.CreateDirectory(outputPath);
            }

            string assetPath = Path.Combine(outputPath, $"{scriptableObjectType.Name}Database.asset");
            assetPath = AssetDatabase.GenerateUniqueAssetPath(assetPath);

            AssetDatabase.CreateAsset(wrapperInstance, assetPath);

            // Add sub-assets
            foreach (var item in list)
            {
                if (item is UnityEngine.Object obj)
                {
                    AssetDatabase.AddObjectToAsset(obj, wrapperInstance);
                }
            }

            Debug.Log($"Created list asset with {list.Count} items at {assetPath}");
        }

        private static bool PopulateScriptableObject(ScriptableObject instance, Dictionary<string, string> data)
        {
            Type type = instance.GetType();
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);

            bool hasMatch = false;

            foreach (var field in fields)
            {
                // Try exact match first
                if (data.TryGetValue(field.Name, out string value))
                {
                    SetFieldValue(instance, field, value);
                    hasMatch = true;
                    continue;
                }

                // Try case-insensitive match
                var matchingKey = data.Keys.FirstOrDefault(k =>
                    string.Equals(k, field.Name, StringComparison.OrdinalIgnoreCase));

                if (matchingKey != null)
                {
                    SetFieldValue(instance, field, data[matchingKey]);
                    hasMatch = true;
                }
            }

            if (!hasMatch)
            {
                Debug.LogWarning($"No matching fields found for ScriptableObject type {type.Name}");
            }

            return hasMatch;
        }

        private static void SetFieldValue(ScriptableObject instance, FieldInfo field, string value)
        {
            try
            {
                object convertedValue = TypeConverter.ConvertValue(value, field.FieldType);
                field.SetValue(instance, convertedValue);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to set field {field.Name}: {e.Message}");
            }
        }

        private static string GetAssetName(Dictionary<string, string> row, string typeName, int index)
        {
            // Try common naming fields
            string[] nameFields = { "Name", "name", "ID", "id", "Key", "key" };

            foreach (var fieldName in nameFields)
            {
                if (row.TryGetValue(fieldName, out string value) && !string.IsNullOrWhiteSpace(value))
                {
                    return SanitizeFileName(value);
                }
            }

            return $"{typeName}_{index:D3}";
        }

        private static string SanitizeFileName(string name)
        {
            char[] invalidChars = Path.GetInvalidFileNameChars();
            string sanitized = new string(name.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
            return sanitized.Trim();
        }

        private static Type CreateListWrapperType(Type itemType)
        {
            // Try to find existing wrapper type
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    if (!type.IsSubclassOf(typeof(ScriptableObject)))
                        continue;

                    var listFields = type.GetFields(BindingFlags.Public | BindingFlags.Instance)
                        .Where(f => f.FieldType.IsGenericType &&
                                   f.FieldType.GetGenericTypeDefinition() == typeof(List<>) &&
                                   f.FieldType.GetGenericArguments()[0] == itemType)
                        .ToList();

                    if (listFields.Count > 0)
                    {
                        return type;
                    }
                }
            }

            Debug.LogWarning($"No wrapper ScriptableObject found with List<{itemType.Name}>. Attempting to use the type itself if it has a list field.");

            // Check if the type itself has a list field
            var selfListFields = itemType.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Where(f => f.FieldType.IsGenericType &&
                           f.FieldType.GetGenericTypeDefinition() == typeof(List<>))
                .ToList();

            if (selfListFields.Count > 0)
            {
                return itemType;
            }

            return null;
        }

        public static List<Type> GetAllScriptableObjectTypes()
        {
            var types = new List<Type>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var assembly in assemblies)
            {
                try
                {
                    var assemblyTypes = assembly.GetTypes()
                        .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(ScriptableObject)))
                        .ToList();

                    types.AddRange(assemblyTypes);
                }
                catch
                {
                    // Skip assemblies that can't be loaded
                }
            }

            return types.OrderBy(t => t.Name).ToList();
        }
    }
}
