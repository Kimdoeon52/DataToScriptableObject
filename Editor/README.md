# CSV to ScriptableObject Converter

Unity에서 CSV 파일을 ScriptableObject로 자동 변환하는 에디터 도구입니다.

![Unity Version](https://img.shields.io/badge/Unity-2019.4%2B-blue)
![License](https://img.shields.io/badge/license-MIT-green)

## 주요 기능

- 🌏 **한국어/영어 UI 지원** - 에디터 윈도우에서 언어 전환 가능
- 📝 **자동 필드 매칭** - CSV 헤더와 ScriptableObject 필드 이름을 자동으로 매칭
- 🎯 **드래그 앤 드롭** - .cs 파일을 직접 드래그하여 선택
- 📋 **드롭다운 선택** - 프로젝트의 모든 ScriptableObject 타입 리스트에서 선택
- 🔄 **두 가지 생성 모드**:
  - **개별 애셋 모드**: CSV의 각 행을 별도의 ScriptableObject 파일로 생성
  - **리스트 모드**: 모든 데이터를 하나의 ScriptableObject에 List로 저장
- 🎨 **다양한 데이터 타입 지원**:
  - 기본 타입: `int`, `float`, `double`, `long`, `bool`, `string`
  - Unity 타입: `Vector2`, `Vector3`, `Vector4`, `Color`, `Quaternion`
  - `Enum`
  - 배열/리스트 (쉼표로 구분된 값)

## 설치 방법

### 방법 1: 직접 복사 (권장)

1. 이 저장소를 다운로드하거나 클론합니다
2. `Editor` 폴더를 Unity 프로젝트의 `Assets/` 아래에 복사합니다
   ```
   YourProject/
   └── Assets/
       └── CSVToScriptableObject/
           └── Editor/
               ├── CSVParser.cs
               ├── TypeConverter.cs
               ├── ScriptableObjectGenerator.cs
               ├── CSVToScriptableObjectWindow.cs
               └── LocalizationSystem.cs
   ```

### 방법 2: Git Submodule

```bash
cd YourUnityProject
git submodule add https://github.com/YOUR_USERNAME/CSV-to-ScriptableObject.git Assets/CSVToScriptableObject
```

## 사용 방법

### 1. ScriptableObject 클래스 생성

```csharp
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Data/Item Data")]
public class ItemData : ScriptableObject
{
    public int ID;
    public string Name;
    public string Description;
    public int Price;
    public float Weight;
    public bool IsStackable;
}
```

### 2. CSV 파일 준비

CSV 파일의 헤더는 ScriptableObject의 필드 이름과 일치해야 합니다 (대소문자 무관).

```csv
ID,Name,Description,Price,Weight,IsStackable
1,Iron Sword,A basic sword,100,3.5,false
2,Health Potion,Restores HP,25,0.5,true
```

### 3. 컨버터 사용

1. Unity 에디터에서 `Tools > CSV to ScriptableObject Converter` 메뉴 선택
2. 우측 상단의 **한국어/English** 토글로 언어 변경 (선택 사항)
3. CSV 파일 선택
4. ScriptableObject 타입 선택 (드래그 앤 드롭 또는 드롭다운)
5. 생성 모드 선택
6. 출력 경로 지정
7. **Generate** 버튼 클릭!

## 생성 모드 설명

### Individual Assets 모드 (개별 애셋)
- CSV의 각 행이 별도의 `.asset` 파일로 생성됩니다
- 파일명은 Name, ID, Key 등의 필드 값을 사용하거나 자동 생성됩니다
- 각 애셋을 개별적으로 관리하고 싶을 때 유용합니다
- 예: `Item_001.asset`, `Item_002.asset`, ...

### Single List Asset 모드 (단일 리스트)
- 모든 데이터가 하나의 Database 애셋에 리스트로 저장됩니다
- ItemDatabase 같은 컨테이너 클래스가 필요합니다
- 런타임에서 데이터를 한 번에 로드하고 관리하기 편리합니다
- 예: `ItemDatabase.asset` (List<ItemData> 포함)

## 데이터 타입 형식

### Vector2, Vector3, Vector4
```csv
Position
"1.5,2.0,3.5"
```

### Color
```csv
IconColor
"1,0,0,1"
```
또는 HEX:
```csv
IconColor
"#FF0000"
```

### 배열/리스트
```csv
Tags
"tag1,tag2,tag3"
```

### Enum
```csv
Type
Weapon
```

## 예제

`Examples` 폴더에 다음이 포함되어 있습니다:
- `ItemData.cs` - 아이템 데이터 ScriptableObject 클래스
- `ItemDatabase.cs` - 리스트 모드용 Database 클래스
- `ItemData_Example.csv` - 10개의 아이템이 포함된 샘플 CSV 파일

## 요구사항

- Unity 2019.4 LTS 이상

## 주의사항

- CSV 파일의 헤더 이름은 ScriptableObject의 필드 이름과 일치해야 합니다 (대소문자 무관)
- 모든 필드는 `public`이어야 합니다
- List 모드를 사용하려면 `List<YourDataType>` 필드를 가진 Database 클래스가 필요합니다
- CSV 파일은 UTF-8 인코딩을 권장합니다

## 라이선스

MIT License - 자유롭게 사용하세요!

## 기여

버그 리포트, 기능 제안, Pull Request 환영합니다!

## 문의

이슈가 있으시면 GitHub Issues에 등록해주세요.
