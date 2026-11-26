# 게임 시간

게임 시계는 시간을 진행하고 `light_use_time`을 통해 낮과 밤의 조명을 바꿉니다. 모드는 `TimeTickEvent`에 반응할 수 있습니다.

## 시간 데이터

`TimeData`는 분 카운터에서 시계 값을 계산합니다. 한 달은 30일이며 1년은 12개월, 총 360일입니다.

| 속성 | 형식 | 의미 |
| --- | --- | --- |
| `Tick` | `long` | 시작 이후 흐른 게임 내 분 |
| `Years` | `int` | 연도 |
| `Months` | `int` | 월(0~11) |
| `Days` | `int` | 일(0~29) |
| `Hours` | `int` | 시(0~23) |
| `Minutes` | `int` | 분(0~59) |
| `Text` | `string` | `"HH:MM"` 형식의 표시 문자열 |

### 시간대 속성

| 속성 | 의미 |
| --- | --- |
| `IsMorning` | 06:00~09:59에 참 |
| `IsDay` | 10:00~17:59에 참 |
| `IsEvening` | 18:00~21:59에 참 |
| `IsNight` | 22:00~05:59에 참 |
| `Phase` | `PhaseType` 단계: `Morning`, `Day`, `Evening`, `Night` |
| `Normalized` | 조명 셰이더가 사용하는 실수 시각 `Hours + Minutes / 60f`. 범위는 0~약 23.983입니다. |

## 시간대

| 단계 | 시간 범위 | 의미 |
| --- | --- | --- |
| `Morning` | 06:00–09:59 | 새벽 조명 |
| `Day` | 10:00–17:59 | 한낮 조명 |
| `Evening` | 18:00–21:59 | 해 질 녘 조명 |
| `Night` | 22:00–05:59 | 어두워서 램프가 도움이 됩니다 |

## 시간 진행

- 활성화된 `TimeTickController`는 실시간 타이머로 시계를 진행합니다.
- 모드 코드는 `GameData.Instance.Runtime.Time.SetTime(minutes)`로 경과 분을 설정할 수 있습니다. 요리와 제작 패널은 `AddTime`으로 레시피에 걸리는 시간만큼 시계를 진행합니다.
- `TimeData.AddTick()`은 1분을 더하고 파생 값을 다시 계산합니다.
- `TimeData.AddTime(years, months, days, hours, minutes)`는 지정한 시간만큼 진행합니다.

## 조명 연동

DSL 명령과 메타데이터의 `light_use_time`이 시간대에 따른 조명을 설정합니다.

```scenario
light_use_time true
```

셰이더는 `TimeData.Normalized`로 장면의 색온도와 램프 밝기를 조절합니다. 플레이어의 램프(`LampData`)는 밤에 광원의 반경과 영향력을 제공합니다.

시나리오 메타데이터 예입니다.

```yaml
scene: home_kitchen
priority: 10
light_use_time: true
---
# scenario body
```

## 저장

저장 파일에 분 카운터를 `long`으로 기록합니다. 불러올 때 시각과 시간대 등의 값을 다시 계산합니다.
