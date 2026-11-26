# 승리 후 영입

선택 모드 `recruiting`은 플레이어 파티에 들어올 수 있는 패배한 적의 명단을 관리합니다. 영입 패널과 저장 데이터를 제공하고 이벤트 버스의 `CharactersDefeatedEvent`에 반응합니다.

## 영입 규칙

`turn_battle_base`는 승리 화면에서 `characters_defeated`를 발행합니다. `source`는 `battle`이며 `character_ids`에는 패배한 템플릿 ID가 있습니다. 다른 게임 시스템도 같은 타입의 이벤트를 낼 수 있습니다. 처리기는 먼저 파티 영입 캐릭터의 최종 체력을 명단에 복사합니다.

템플릿이 없거나 `RecruitmentChance`가 0 이하이거나 이미 명단에 있으면 넘어갑니다. 모든 조건이 통과하면 1부터 100까지 굴린 값이 `RecruitmentChance` 이하여야 합니다. `cthangover_game`의 `werewolf_girl_1`은 50으로 설정되어 있습니다.

기본 조건 `enslave`는 현재 게임의 전역 `SkillData`에서 플레이어가 `slave_master`를 보유하는지 검사합니다. 확률 판정은 템플릿에 설정된 값을 씁니다.

## 명단과 파티

`Recruit`는 인스턴스 `ID`, 템플릿 `CharacterID`, `Properties`를 갖습니다. 이미 있는 템플릿이면 `RecruitingData.Instance.Add(id, characterID)`가 기존 기록을 돌려줍니다. 새 기록은 `Health = 10`으로 시작하며 `ConfigureRecruit`를 실행합니다.

영입 패널에서 파티에 추가하면 일반 캐릭터 기록을 만들거나 다시 사용하며 전투 파티에 넣습니다. `RecruitPartyBridge`는 기록과 명단의 체력을 동기화합니다. 전투 파티에서 나가면 기록과 진행은 남습니다. 명단에서 제거하면 파티 항목과 캐릭터 기록도 삭제합니다.

`NutritionBehaviour`는 `FullnessTime`을 저장합니다. 음식을 먹지 않고 게임 틱 `24 * 4 * 60`을 넘기면 체력이 양수인 동안 틱마다 1이 줄어듭니다.

## 사용자 정의 조건과 동작

다른 모드의 `depends`에 `recruiting>=0.1.0`을 넣습니다. 추가 조건은 `IRecruitCondition`, 초기화와 주기적 갱신 및 정리는 `IRecruitBehaviour`를 구현합니다. `RecruitConditionConsumer`와 `RecruitBehaviourConsumer`는 모드 로드 시 등록하고 언로드 시 해제합니다. 조건은 모두 통과해야 합니다. 각 동작은 명단의 모든 영입 캐릭터를 받습니다.

```csharp
public interface IRecruitCondition
{
    string Id { get; }
    bool CanRecruit(Character enemy, RuntimeData runtime);
}

public interface IRecruitBehaviour
{
    string Id { get; }
    void ConfigureRecruit(Recruit recruit, RuntimeData runtime);
    void OnTick(Recruit recruit, RuntimeData runtime, long currentTick);
    void OnRemove(Recruit recruit, RuntimeData runtime);
}
```

## 저장과 이야기 캐릭터

모드는 `recruiting` 슬롯에 `Recruits`를 씁니다. 불러오면 저장된 명단으로 바꾸고 속성을 복원하며 `ConfigureRecruit`는 다시 실행하지 않습니다. 새 게임은 명단을 비웁니다.

이야기에서 캐릭터를 파티에 넣을 때는 `characters_base`의 `party.add`를 씁니다. 예시는 Murakami 시나리오에 나옵니다. 알림은 메시지만 표시합니다. 이 명령들은 이야기의 파티 데이터에 적용됩니다.

```scenario
action party.add id=Murakami
action character.send_notification type=Murakami
```

- [캐릭터](../characters/)
- [스킬](../skills/)
- [모드 이벤트](../events/)
- [저장 데이터](../save/data-model.md)
