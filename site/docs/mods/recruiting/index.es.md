# Reclutamiento tras la victoria

El mod opcional `recruiting` mantiene una lista de enemigos derrotados que pueden unirse al grupo. Proporciona el panel de reclutas, guarda sus datos y responde a `CharactersDefeatedEvent` en el bus de eventos.

## Reglas de reclutamiento

En la pantalla de victoria, `turn_battle_base` publica `characters_defeated` con `source` igual a `battle` y los ID de las plantillas derrotadas en `character_ids`. Otros sistemas pueden publicar el mismo evento tipado. El manejador copia primero la salud final de los reclutas del grupo a sus registros.

Para cada plantilla derrotada, se omiten las que falten, las que tengan `RecruitmentChance` de cero o menos y las que ya estén en la lista. Si se cumplen todas las condiciones, la tirada de 1 a 100 debe ser menor o igual a `RecruitmentChance`. `werewolf_girl_1` en `cthangover_game` tiene un valor de 50.

La condición integrada `enslave` comprueba si el jugador posee `slave_master` en el `SkillData` global de la partida. La tirada usa la probabilidad configurada en la plantilla.

## Lista y grupo

`Recruit` contiene un `ID` de instancia, un `CharacterID` de plantilla y `Properties`. `RecruitingData.Instance.Add(id, characterID)` devuelve el registro existente si su plantilla ya está en la lista. Un registro nuevo empieza con `Health = 10` y ejecuta `ConfigureRecruit`.

Añadir un recluta al grupo desde el panel crea o reutiliza su registro de personaje y lo incorpora al equipo de combate. `RecruitPartyBridge` sincroniza la salud entre el personaje y la lista. Salir del equipo conserva el registro y su progreso. Quitar al recluta de la lista elimina su entrada de grupo y su registro.

`NutritionBehaviour` guarda `FullnessTime`. Pasados más de `24 * 4 * 60` ticks del juego sin comer, quita un punto de salud por tick mientras la salud sea positiva.

## Condiciones y comportamientos propios

En otro mod, declara `recruiting>=0.1.0` en `depends`. Implementa `IRecruitCondition` para añadir una condición y `IRecruitBehaviour` para inicializar, actualizar y limpiar. `RecruitConditionConsumer` y `RecruitBehaviourConsumer` registran las implementaciones al cargar y las retiran al descargar. Todas las condiciones deben cumplirse. Cada comportamiento recibe todos los reclutas.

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

## Guardado y personajes de historia

El mod escribe `Recruits` en la ranura `recruiting`. Cargar sustituye la lista por las entradas guardadas y restaura sus propiedades sin repetir `ConfigureRecruit`. Una partida nueva vacía la lista.

Para incorporar un personaje de historia, usa `party.add` de `characters_base`. El ejemplo aparece en el guion de Murakami. El aviso solo muestra un mensaje. Estas órdenes operan sobre el grupo de la historia.

```scenario
action party.add id=Murakami
action character.send_notification type=Murakami
```

- [Personajes](../characters/)
- [Habilidades](../skills/)
- [Eventos de mods](../events/)
- [Datos guardados](../save/data-model.md)
