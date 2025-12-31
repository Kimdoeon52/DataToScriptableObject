using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DataToScriptableObject.Editor
{
    public class CSVToScriptableObjectWindow : EditorWindow
    {
        private string csvPath = "";
        private string outputPath = "Assets/Data/ScriptableObjects";
        private GenerationMode generationMode = GenerationMode.IndividualAssets;

        private List<Type> availableTypes = new List<Type>();
        private string[] typeNames = new string[0];
        private int selectedTypeIndex = 0;

        private MonoScript selectedScript;
        private Type selectedTypeFromScript;

        private Language currentLanguage = Language.English;

        private Vector2 scrollPosition;
        private GUIStyle headerStyle;
        private GUIStyle boxStyle;

        [MenuItem("Tools/CSV to ScriptableObject Converter")]
        public static void ShowWindow()
        {
            var window = GetWindow<CSVToScriptableObjectWindow>("CSV to SO Converter");
            window.minSize = new Vector2(400, 550);
            window.Show();
        }

        private void OnEnable()
        {
            RefreshScriptableObjectTypes();
        }

        private void InitStyles()
        {
            if (headerStyle == null)
            {
                headerStyle = new GUIStyle(EditorStyles.boldLabel)
                {
                    fontSize = 14,
                    alignment = TextAnchor.MiddleCenter,
                    margin = new RectOffset(0, 0, 10, 10)
                };
            }

            if (boxStyle == null)
            {
                boxStyle = new GUIStyle(GUI.skin.box)
                {
                    padding = new RectOffset(10, 10, 10, 10),
                    margin = new RectOffset(5, 5, 5, 5)
                };
            }
        }

        private void OnGUI()
        {
            InitStyles();

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            // Language Toggle
            DrawLanguageToggle();

            GUILayout.Space(10);
            EditorGUILayout.LabelField(LocalizationSystem.Get("window_title", currentLanguage), headerStyle);
            GUILayout.Space(10);

            EditorGUILayout.BeginVertical(boxStyle);
            DrawCSVSelection();
            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical(boxStyle);
            DrawScriptableObjectTypeSelection();
            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical(boxStyle);
            DrawGenerationModeSelection();
            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical(boxStyle);
            DrawOutputPathSelection();
            EditorGUILayout.EndVertical();

            GUILayout.Space(10);
            DrawGenerateButton();
            GUILayout.Space(10);

            DrawInstructions();

            EditorGUILayout.EndScrollView();
        }

        private void DrawLanguageToggle()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();

            EditorGUI.BeginChangeCheck();
            bool isKorean = GUILayout.Toggle(currentLanguage == Language.Korean, "한국어", EditorStyles.miniButtonLeft, GUILayout.Width(60));
            bool isEnglish = GUILayout.Toggle(currentLanguage == Language.English, "English", EditorStyles.miniButtonRight, GUILayout.Width(60));

            if (EditorGUI.EndChangeCheck())
            {
                if (isKorean)
                    currentLanguage = Language.Korean;
                else if (isEnglish)
                    currentLanguage = Language.English;
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawCSVSelection()
        {
            EditorGUILayout.LabelField(LocalizationSystem.Get("section_csv", currentLanguage), EditorStyles.boldLabel);
            GUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.TextField(LocalizationSystem.Get("csv_path", currentLanguage), csvPath);
            if (GUILayout.Button(LocalizationSystem.Get("browse", currentLanguage), GUILayout.Width(70)))
            {
                string path = EditorUtility.OpenFilePanel(
                    LocalizationSystem.Get("select_csv_file", currentLanguage),
                    Application.dataPath,
                    "csv"
                );
                if (!string.IsNullOrEmpty(path))
                {
                    csvPath = path;
                }
            }
            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(csvPath) && File.Exists(csvPath))
            {
                EditorGUILayout.HelpBox(
                    $"{LocalizationSystem.Get("file_found", currentLanguage)}: {Path.GetFileName(csvPath)}",
                    MessageType.Info
                );
                DrawCSVPreview();
            }
            else if (!string.IsNullOrEmpty(csvPath))
            {
                EditorGUILayout.HelpBox(LocalizationSystem.Get("file_not_found", currentLanguage), MessageType.Error);
            }
        }

        private void DrawCSVPreview()
        {
            GUILayout.Space(5);
            EditorGUILayout.LabelField(LocalizationSystem.Get("csv_preview", currentLanguage), EditorStyles.miniLabel);

            try
            {
                var csvData = CSVParser.ParseCSV(csvPath);
                if (csvData != null && csvData.Headers.Count > 0)
                {
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.LabelField(
                        $"{LocalizationSystem.Get("headers", currentLanguage)}: {string.Join(", ", csvData.Headers)}",
                        EditorStyles.wordWrappedMiniLabel
                    );
                    EditorGUILayout.LabelField(
                        $"{LocalizationSystem.Get("rows", currentLanguage)}: {csvData.Rows.Count}",
                        EditorStyles.miniLabel
                    );
                    EditorGUILayout.EndVertical();
                }
            }
            catch (Exception e)
            {
                EditorGUILayout.HelpBox(
                    $"{LocalizationSystem.Get("error_reading_csv", currentLanguage)}: {e.Message}",
                    MessageType.Warning
                );
            }
        }

        private void DrawScriptableObjectTypeSelection()
        {
            EditorGUILayout.LabelField(LocalizationSystem.Get("section_type", currentLanguage), EditorStyles.boldLabel);
            GUILayout.Space(5);

            // Drag and Drop option
            EditorGUI.BeginChangeCheck();
            selectedScript = (MonoScript)EditorGUILayout.ObjectField(
                LocalizationSystem.Get("drag_script", currentLanguage),
                selectedScript,
                typeof(MonoScript),
                false
            );
            if (EditorGUI.EndChangeCheck() && selectedScript != null)
            {
                Type scriptType = selectedScript.GetClass();
                if (scriptType != null && scriptType.IsSubclassOf(typeof(ScriptableObject)))
                {
                    selectedTypeFromScript = scriptType;
                    selectedTypeIndex = -1;
                }
                else
                {
                    EditorUtility.DisplayDialog(
                        LocalizationSystem.Get("invalid_script_title", currentLanguage),
                        LocalizationSystem.Get("invalid_script_message", currentLanguage),
                        LocalizationSystem.Get("ok", currentLanguage)
                    );
                    selectedScript = null;
                    selectedTypeFromScript = null;
                }
            }

            // Show selected type from drag and drop
            if (selectedTypeFromScript != null)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField(
                    $"{LocalizationSystem.Get("selected", currentLanguage)}: {selectedTypeFromScript.Name}",
                    EditorStyles.boldLabel
                );
                EditorGUILayout.LabelField(
                    $"{LocalizationSystem.Get("namespace", currentLanguage)}: {selectedTypeFromScript.Namespace}",
                    EditorStyles.miniLabel
                );
                EditorGUILayout.EndVertical();
                DrawTypeFieldsPreview(selectedTypeFromScript);
            }
            else
            {
                // Or use dropdown
                GUILayout.Space(10);
                EditorGUILayout.LabelField("OR", EditorStyles.centeredGreyMiniLabel);
                GUILayout.Space(5);

                EditorGUILayout.BeginHorizontal();
                selectedTypeIndex = EditorGUILayout.Popup(
                    LocalizationSystem.Get("select_from_list", currentLanguage),
                    selectedTypeIndex,
                    typeNames
                );

                if (GUILayout.Button(LocalizationSystem.Get("refresh", currentLanguage), GUILayout.Width(70)))
                {
                    RefreshScriptableObjectTypes();
                }
                EditorGUILayout.EndHorizontal();

                if (availableTypes.Count == 0)
                {
                    EditorGUILayout.HelpBox(
                        LocalizationSystem.Get("no_types_found", currentLanguage),
                        MessageType.Warning
                    );
                }
                else if (selectedTypeIndex >= 0 && selectedTypeIndex < availableTypes.Count)
                {
                    DrawTypeFieldsPreview(availableTypes[selectedTypeIndex]);
                }
            }
        }

        private void DrawTypeFieldsPreview(Type type)
        {
            GUILayout.Space(5);
            EditorGUILayout.LabelField(LocalizationSystem.Get("fields", currentLanguage), EditorStyles.miniLabel);

            var fields = type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            foreach (var field in fields)
            {
                EditorGUILayout.LabelField($"• {field.Name} ({field.FieldType.Name})", EditorStyles.wordWrappedMiniLabel);
            }
            EditorGUILayout.EndVertical();
        }

        private void DrawGenerationModeSelection()
        {
            EditorGUILayout.LabelField(LocalizationSystem.Get("section_mode", currentLanguage), EditorStyles.boldLabel);
            GUILayout.Space(5);

            generationMode = (GenerationMode)EditorGUILayout.EnumPopup(
                LocalizationSystem.Get("mode", currentLanguage),
                generationMode
            );

            string helpText = generationMode == GenerationMode.IndividualAssets
                ? LocalizationSystem.Get("mode_individual_help", currentLanguage)
                : LocalizationSystem.Get("mode_list_help", currentLanguage);

            EditorGUILayout.HelpBox(helpText, MessageType.Info);
        }

        private void DrawOutputPathSelection()
        {
            EditorGUILayout.LabelField(LocalizationSystem.Get("section_output", currentLanguage), EditorStyles.boldLabel);
            GUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();
            outputPath = EditorGUILayout.TextField(LocalizationSystem.Get("output_folder", currentLanguage), outputPath);
            if (GUILayout.Button(LocalizationSystem.Get("browse", currentLanguage), GUILayout.Width(70)))
            {
                string path = EditorUtility.OpenFolderPanel(
                    LocalizationSystem.Get("select_output_folder", currentLanguage),
                    "Assets",
                    ""
                );
                if (!string.IsNullOrEmpty(path))
                {
                    if (path.StartsWith(Application.dataPath))
                    {
                        outputPath = "Assets" + path.Substring(Application.dataPath.Length);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog(
                            LocalizationSystem.Get("invalid_path_title", currentLanguage),
                            LocalizationSystem.Get("invalid_path_message", currentLanguage),
                            LocalizationSystem.Get("ok", currentLanguage)
                        );
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawGenerateButton()
        {
            GUI.enabled = CanGenerate();

            if (GUILayout.Button(LocalizationSystem.Get("generate", currentLanguage), GUILayout.Height(40)))
            {
                Generate();
            }

            GUI.enabled = true;

            if (!CanGenerate())
            {
                EditorGUILayout.HelpBox(
                    LocalizationSystem.Get("select_csv_and_type", currentLanguage),
                    MessageType.Warning
                );
            }
        }

        private void DrawInstructions()
        {
            GUILayout.Space(10);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(LocalizationSystem.Get("instructions_title", currentLanguage), EditorStyles.boldLabel);
            EditorGUILayout.LabelField(LocalizationSystem.Get("instructions_1", currentLanguage), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField(LocalizationSystem.Get("instructions_2", currentLanguage), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField(LocalizationSystem.Get("instructions_3", currentLanguage), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField(LocalizationSystem.Get("instructions_4", currentLanguage), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField(LocalizationSystem.Get("instructions_5", currentLanguage), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }

        private void RefreshScriptableObjectTypes()
        {
            availableTypes = ScriptableObjectGenerator.GetAllScriptableObjectTypes();

            // Use simple names for better readability
            typeNames = availableTypes.Select(t =>
            {
                if (string.IsNullOrEmpty(t.Namespace))
                    return t.Name;
                return $"{t.Name} ({t.Namespace})";
            }).ToArray();

            if (selectedTypeIndex >= typeNames.Length)
            {
                selectedTypeIndex = 0;
            }
        }

        private bool CanGenerate()
        {
            bool hasValidCSV = !string.IsNullOrEmpty(csvPath) && File.Exists(csvPath);
            bool hasValidType = selectedTypeFromScript != null ||
                               (availableTypes.Count > 0 && selectedTypeIndex >= 0 && selectedTypeIndex < availableTypes.Count);

            return hasValidCSV && hasValidType;
        }

        private void Generate()
        {
            try
            {
                // Use drag-and-drop type if available, otherwise use dropdown selection
                Type selectedType = selectedTypeFromScript != null
                    ? selectedTypeFromScript
                    : availableTypes[selectedTypeIndex];

                ScriptableObjectGenerator.GenerateFromCSV(
                    csvPath,
                    selectedType,
                    outputPath,
                    generationMode
                );

                string successMessage = string.Format(
                    LocalizationSystem.Get("success_message", currentLanguage),
                    selectedType.Name,
                    generationMode,
                    outputPath
                );

                EditorUtility.DisplayDialog(
                    LocalizationSystem.Get("success_title", currentLanguage),
                    successMessage,
                    LocalizationSystem.Get("ok", currentLanguage)
                );
            }
            catch (Exception e)
            {
                string errorMessage = string.Format(
                    LocalizationSystem.Get("error_message", currentLanguage),
                    e.Message
                );

                EditorUtility.DisplayDialog(
                    LocalizationSystem.Get("error_title", currentLanguage),
                    errorMessage,
                    LocalizationSystem.Get("ok", currentLanguage)
                );
                Debug.LogError($"Generation failed: {e}");
            }
        }
    }
}
