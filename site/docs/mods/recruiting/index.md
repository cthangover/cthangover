# Recruiting after a victory

The optional `recruiting` mod manages a roster of defeated enemies who can join the player’s party. It supplies the Recruits panel, owns the roster and save data, and responds to `CharactersDefeatedEvent` on the event bus.

## Recruitment rules

`turn_battle_base` publishes `characters_defeated` on its victory screen with `source` set to `battle` and the defeated template IDs in `character_ids`. Other gameplay systems can publish the same typed event. The recruiting handler first copies the final health of party recruits back into their roster entries.

For each defeated template the handler skips missing entries, a `RecruitmentChance` of zero or less, and templates already on the roster. After all conditions pass, a roll from 1 to 100 must be at most `RecruitmentChance`. `werewolf_girl_1` in `cthangover_game` has a configured chance of 50.

The built-in condition `enslave` checks that the player owns `slave_master`. It reads the global `SkillData` for the current game. The roll uses the template’s configured chance.

## Roster and party

`Recruit` holds an instance `ID`, its template `CharacterID` and a `Properties` bag. `RecruitingData.Instance.Add(id, characterID)` returns the existing entry if the template is already present. A new entry starts with `Health = 10` and runs `ConfigureRecruit`.

In the Recruits panel, adding a recruit to the party creates or reuses its standard character record and joins the battle set. `RecruitPartyBridge` synchronizes health between that record and the roster. Leaving the battle set preserves the record and its progress. Removing the recruit from the roster removes its party entry and record.

`NutritionBehaviour` stores `FullnessTime`. After more than `24 * 4 * 60` game ticks without food, it removes one health point per tick while health is positive.

## Custom conditions and behaviours

In another mod, declare `recruiting>=0.1.0` in `depends`. Implement `IRecruitCondition` for an additional gate and `IRecruitBehaviour` for initialization, periodic updates and cleanup. `RecruitConditionConsumer` and `RecruitBehaviourConsumer` register implementations at load and unregister them at unload. Every condition must pass. Each registered behaviour receives all recruits.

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

## Save data and story characters

The mod writes `Recruits` under the `recruiting` save slot. Loading replaces the roster with saved entries and restores their properties without re-running `ConfigureRecruit`. A new game clears the roster.

For a character joining through the story, use `party.add` from `characters_base`. This example is used in the Murakami scenario. The notification only displays a message. These commands operate on story party data.

```scenario
action party.add id=Murakami
action character.send_notification type=Murakami
```

- [Characters](../characters/)
- [Skills](../skills/)
- [Mod events](../events/)
- [Save data](../save/data-model.md)
