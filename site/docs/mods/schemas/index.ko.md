# 편집기와 검증용 스키마

모드의 `schemas/`에 JSON 스키마를 둡니다. `schema_base`는 시나리오 액션, 명령과 엔티티 종류의 설명을 합칩니다. `schema_tools`는 이 설명으로 편집 컨트롤을 만듭니다. 검증기와 리소스 아틀라스도 사용합니다.

## 엔진 모드 예제

`stats_base`의 `stat.add`, `stat_checks`의 `check`, 그리고 `equipment`가 `item`에 추가한 필드의 일부입니다. 코드에서 평소처럼 등록하고 스키마에도 같은 ID를 씁니다.

```json
{
  "Actions": [{
    "Id": "stat.add",
    "Name": "stats/schema/stats/add",
    "Params": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "value", "Type": "number", "Default": "1" },
      { "Key": "who", "Type": "who" }
    ]
  }],
  "Commands": [{
    "Id": "check",
    "Arrow": "checks/schema/checks/arrow_success",
    "Positional": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "difficulty", "Type": "int", "Required": true }
    ],
    "Params": [{ "Key": "else", "Type": "label" }, { "Key": "dice", "Type": "text" }]
  }],
  "Kinds": [{
    "Kind": "item",
    "Fields": [
      { "Key": "Equip", "Type": "pick", "Kind": "equip_slot", "From": "Accepts" },
      { "Key": "Traits", "Type": "list", "Of": [
        { "Key": "Stat", "Type": "ref", "Kind": "stat", "Required": true },
        { "Key": "Add", "Type": "number" }
      ] }
    ]
  }]
}
```

## 필드와 병합 규칙

같은 `Id`의 `Actions`나 `Commands` 항목은 로드 순서대로 전체를 덮어씁니다. `Kinds`는 `Key`의 대소문자를 구분하지 않고 `Fields`를 병합합니다. 다른 모드의 종류에도 필드를 추가할 수 있습니다.

`Name`과 `Description`은 현지화 키입니다. `Required`는 검증기의 필수값, `Default`는 폼의 기본값입니다. 실행 핸들러와 같은 기본값을 지정하세요.

| 타입 | 설정 또는 용도 |
| --- | --- |
| `text`, `locale` | 일반 텍스트와 번역이 있는 현지화 키. |
| `int`, `number`, `bool` | 정수, 소수와 불리언. |
| `choice` | `Options`는 허용 값입니다. 검증은 0부터 시작하는 인덱스도 허용합니다. |
| `ref`, `ref_list` | `Kind` 엔티티 참조 또는 목록. |
| `who`, `scene`, `picture`, `flag`, `label` | 캐릭터, 장면, `Group` 리소스, 플래그 또는 라벨. |
| `formula`, `condition` | 숫자 수식 또는 공통 조건식. |
| `list`, `map` | `Of`의 항목 구조 또는 `Kind` 키를 쓰는 맵. |
| `pick` | `Kind` 엔티티에서 `From` 값을 수집합니다. 장비 슬롯의 `Accepts`가 예입니다. 선택 값은 엔티티 ID와 독립적입니다. |
| `stages`, `json` | 현지화된 번호 있는 퀘스트 단계와 임의 JSON. |

모르는 타입은 텍스트로 엽니다.

## 스키마를 사용하는 도구

데이터 편집기(`schema_data_editor`)는 종류와 모드 항목을 나열하고 필드와 실제 리소스 선택기를 만듭니다. 저장은 바뀐 JSON과 언어 파일을 쓰고 캐시를 비운 뒤 색인을 갱신합니다.

명령 팔레트(`schema_palette`)는 폼에서 DSL 줄을 만들어 검사하고 열린 시나리오에 넣습니다. 아이템과 캐릭터 편집기는 다른 모드의 추가 필드를 표시합니다. 검증기는 누락 또는 알 수 없는 매개변수, 값, 참조와 조건을 확인합니다.

## 다른 모드 데이터 편집

데이터 편집기는 의존 모드의 항목을 표시할 수 있습니다. 편집하면 바뀐 필드를 `patches/<kind>/<mod>.json`에 씁니다. 개별 필드나 레코드 전체를 상속 값으로 되돌릴 수 있습니다. 폼에 없는 필드는 유지됩니다. [엔티티 패치](../patches/)를 참조하세요.

이름 변경은 선택한 모드의 변경과 다른 모드의 참조를 미리 보여 줍니다. 확인하면 선택한 모드만 쓰며 실행 취소는 기존 파일을 복원합니다. 기존 저장과 RPG 배치 ID에는 별도 마이그레이션 규칙이 있습니다.
