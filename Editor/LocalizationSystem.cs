using System.Collections.Generic;

namespace DataToScriptableObject.Editor
{
    public enum Language
    {
        Korean,
        English
    }

    public static class LocalizationSystem
    {
        private static readonly Dictionary<string, Dictionary<Language, string>> texts = new Dictionary<string, Dictionary<Language, string>>
        {
            // Window Title
            { "window_title", new Dictionary<Language, string> { { Language.Korean, "CSV to ScriptableObject 변환기" }, { Language.English, "CSV to ScriptableObject Converter" } } },

            // Section Headers
            { "section_csv", new Dictionary<Language, string> { { Language.Korean, "1. CSV 파일 선택" }, { Language.English, "1. Select CSV File" } } },
            { "section_type", new Dictionary<Language, string> { { Language.Korean, "2. ScriptableObject 타입 선택" }, { Language.English, "2. Select ScriptableObject Type" } } },
            { "section_mode", new Dictionary<Language, string> { { Language.Korean, "3. 생성 모드 선택" }, { Language.English, "3. Select Generation Mode" } } },
            { "section_output", new Dictionary<Language, string> { { Language.Korean, "4. 출력 경로 지정" }, { Language.English, "4. Select Output Path" } } },

            // Labels
            { "csv_path", new Dictionary<Language, string> { { Language.Korean, "CSV 경로" }, { Language.English, "CSV Path" } } },
            { "drag_script", new Dictionary<Language, string> { { Language.Korean, "스크립트를 여기에 드래그" }, { Language.English, "Drag Script Here" } } },
            { "select_from_list", new Dictionary<Language, string> { { Language.Korean, "리스트에서 선택" }, { Language.English, "Select from List" } } },
            { "selected", new Dictionary<Language, string> { { Language.Korean, "선택됨" }, { Language.English, "Selected" } } },
            { "namespace", new Dictionary<Language, string> { { Language.Korean, "네임스페이스" }, { Language.English, "Namespace" } } },
            { "fields", new Dictionary<Language, string> { { Language.Korean, "필드 목록:" }, { Language.English, "Fields:" } } },
            { "mode", new Dictionary<Language, string> { { Language.Korean, "모드" }, { Language.English, "Mode" } } },
            { "output_folder", new Dictionary<Language, string> { { Language.Korean, "출력 폴더" }, { Language.English, "Output Folder" } } },
            { "browse", new Dictionary<Language, string> { { Language.Korean, "찾아보기" }, { Language.English, "Browse" } } },
            { "refresh", new Dictionary<Language, string> { { Language.Korean, "새로고침" }, { Language.English, "Refresh" } } },
            { "generate", new Dictionary<Language, string> { { Language.Korean, "ScriptableObject 생성하기" }, { Language.English, "Generate ScriptableObjects" } } },

            // Messages
            { "file_found", new Dictionary<Language, string> { { Language.Korean, "파일 발견" }, { Language.English, "File found" } } },
            { "file_not_found", new Dictionary<Language, string> { { Language.Korean, "파일을 찾을 수 없습니다!" }, { Language.English, "File not found!" } } },
            { "csv_preview", new Dictionary<Language, string> { { Language.Korean, "CSV 미리보기:" }, { Language.English, "CSV Preview:" } } },
            { "headers", new Dictionary<Language, string> { { Language.Korean, "헤더" }, { Language.English, "Headers" } } },
            { "rows", new Dictionary<Language, string> { { Language.Korean, "행 개수" }, { Language.English, "Rows" } } },
            { "error_reading_csv", new Dictionary<Language, string> { { Language.Korean, "CSV 읽기 오류" }, { Language.English, "Error reading CSV" } } },
            { "no_types_found", new Dictionary<Language, string> { { Language.Korean, "ScriptableObject 타입을 찾을 수 없습니다. 먼저 ScriptableObject 클래스를 생성하세요." }, { Language.English, "No ScriptableObject types found. Please create a ScriptableObject class first." } } },
            { "invalid_script_title", new Dictionary<Language, string> { { Language.Korean, "잘못된 스크립트" }, { Language.English, "Invalid Script" } } },
            { "invalid_script_message", new Dictionary<Language, string> { { Language.Korean, "ScriptableObject 스크립트를 선택하세요." }, { Language.English, "Please select a ScriptableObject script." } } },
            { "select_csv_and_type", new Dictionary<Language, string> { { Language.Korean, "CSV 파일과 ScriptableObject 타입을 선택하세요." }, { Language.English, "Please select a CSV file and a ScriptableObject type to continue." } } },
            { "invalid_path_title", new Dictionary<Language, string> { { Language.Korean, "잘못된 경로" }, { Language.English, "Invalid Path" } } },
            { "invalid_path_message", new Dictionary<Language, string> { { Language.Korean, "출력 경로는 Assets 폴더 내부에 있어야 합니다." }, { Language.English, "Output path must be inside the Assets folder." } } },

            // Generation Mode
            { "mode_individual", new Dictionary<Language, string> { { Language.Korean, "개별 애셋" }, { Language.English, "Individual Assets" } } },
            { "mode_list", new Dictionary<Language, string> { { Language.Korean, "단일 리스트 애셋" }, { Language.English, "Single List Asset" } } },
            { "mode_individual_help", new Dictionary<Language, string> {
                { Language.Korean, "CSV의 각 행마다 별도의 ScriptableObject 애셋 파일을 생성합니다.\n예: Item_001.asset, Item_002.asset, ..." },
                { Language.English, "Each CSV row will create a separate ScriptableObject asset file.\nExample: Item_001.asset, Item_002.asset, ..." }
            } },
            { "mode_list_help", new Dictionary<Language, string> {
                { Language.Korean, "모든 CSV 행을 하나의 ScriptableObject에 리스트로 저장합니다.\n예: ItemDatabase.asset (List<Item> 포함)" },
                { Language.English, "All CSV rows will be stored as a list in a single ScriptableObject asset.\nExample: ItemDatabase.asset (containing List<Item>)" }
            } },

            // Instructions
            { "instructions_title", new Dictionary<Language, string> { { Language.Korean, "사용 방법:" }, { Language.English, "Instructions:" } } },
            { "instructions_1", new Dictionary<Language, string> {
                { Language.Korean, "1. ScriptableObject 필드 이름과 일치하는 헤더가 있는 CSV 파일을 준비하세요" },
                { Language.English, "1. Prepare your CSV file with headers matching your ScriptableObject field names" }
            } },
            { "instructions_2", new Dictionary<Language, string> {
                { Language.Korean, "2. public 필드가 있는 ScriptableObject 클래스를 생성하세요" },
                { Language.English, "2. Create a ScriptableObject class with public fields" }
            } },
            { "instructions_3", new Dictionary<Language, string> {
                { Language.Korean, "3. CSV 파일과 대상 ScriptableObject 타입을 선택하세요" },
                { Language.English, "3. Select your CSV file and target ScriptableObject type" }
            } },
            { "instructions_4", new Dictionary<Language, string> {
                { Language.Korean, "4. 생성 모드를 선택하세요 (개별 또는 리스트)" },
                { Language.English, "4. Choose generation mode (Individual or List)" }
            } },
            { "instructions_5", new Dictionary<Language, string> {
                { Language.Korean, "5. 생성하기 버튼을 클릭하세요!" },
                { Language.English, "5. Click Generate!" }
            } },

            // Dialogs
            { "success_title", new Dictionary<Language, string> { { Language.Korean, "성공" }, { Language.English, "Success" } } },
            { "success_message", new Dictionary<Language, string> {
                { Language.Korean, "ScriptableObject 생성 완료!\n타입: {0}\n모드: {1}\n출력: {2}" },
                { Language.English, "ScriptableObjects generated successfully!\nType: {0}\nMode: {1}\nOutput: {2}" }
            } },
            { "error_title", new Dictionary<Language, string> { { Language.Korean, "오류" }, { Language.English, "Error" } } },
            { "error_message", new Dictionary<Language, string> {
                { Language.Korean, "ScriptableObject 생성 실패:\n{0}" },
                { Language.English, "Failed to generate ScriptableObjects:\n{0}" }
            } },
            { "ok", new Dictionary<Language, string> { { Language.Korean, "확인" }, { Language.English, "OK" } } },
            { "select_csv_file", new Dictionary<Language, string> { { Language.Korean, "CSV 파일 선택" }, { Language.English, "Select CSV File" } } },
            { "select_output_folder", new Dictionary<Language, string> { { Language.Korean, "출력 폴더 선택" }, { Language.English, "Select Output Folder" } } },
        };

        public static string Get(string key, Language language)
        {
            if (texts.TryGetValue(key, out var translations))
            {
                if (translations.TryGetValue(language, out var text))
                {
                    return text;
                }
            }
            return $"[{key}]";
        }
    }
}
