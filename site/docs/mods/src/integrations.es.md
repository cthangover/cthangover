# Integraciones, consumidores y recarga

## Integraciones condicionales

Una integración entra en el conjunto cargado solo si están presentes su mod propietario y todos sus socios declarados. El juego selecciona sus socios en la colección. Ejemplo de declaración del propietario.

```json
{"integrations": [{"id": "battles", "with": ["turn_battle_base"]}]}
```

`integrations/battles/manifest.json` y sus fuentes y datos forman el mod virtual `<host>__battles`. `path` puede indicar otro directorio. El mod virtual depende del propietario y de los socios de forma implícita. Su manifiesto puede añadir dependencias. No tiene ficha activable aparte. Se vuelve a calcular al iniciar o cambiar de juego en el proceso.

`rpg__battles` añade combates por turnos y encuentros aleatorios al RPG. `turn_battle_base__quests` aplica resultados de combate a las misiones. El RPG puede usarse sin motor de combate y el combate sin misiones. Para pruebas se usa el mecanismo independiente `test_suites`.

Una integración puede aportar código o datos condicionales que se usan cuando se cargan el mod propietario y sus socios. Los datos de guardado pertenecen al mod que los gestiona.

## Descubrimiento de extensiones

`ModAssemblyLoader.RegisterAssembly(assembly, modId)` pasa los ensamblados por `AssemblyConsumerRegistry`. Los consumidores del núcleo registran acciones, inicializadores, guardado, ajustes, descubrimiento, herramientas, eventos, construcción TSCN y carga de recursos. Un mod puede declarar una subclase pública de `ModTypeConsumer<T>` con constructor sin argumentos, `Id` único y métodos `Add` y `Remove`.

El consumidor recibe implementaciones de ensamblados ya registrados, incluido el suyo, y de los siguientes. La descarga llama a `Remove` para las contribuciones de ese ensamblado. Cada registro debe liberar instancias y referencias. Una lista estática con una instancia antigua impide liberar el ensamblado. Así se conectan estrategias de expresiones, fábricas de avatares y emisores ambientales.

El espacio de nombres es `Cthangover.Core.Mods.Consumers`. Las fuentes están en `Core/Mods/Consumers/`. Cada registro nuevo declara su consumidor mediante la API pública. Consulta [Fuentes C#](index.md) para las demás reglas de compilación.

## Recarga en ejecución

El editor de Godot activa la vigilancia por defecto, excepto en pruebas o atlas. En las exportaciones usa `--hot-reload` después de `--`. `--no-hot-reload` tiene prioridad.

Se vigilan cambios en código, manifiestos, datos, escenas, traducciones y recursos. Se omiten directorios de compilación, archivos auxiliares del editor y temporales. Al cambiar un archivo aparece el botón de recarga. Pulsa el botón o `Ctrl+Shift+R` para empezar. El motor prepara y compila el conjunto. Si falla, la versión anterior sigue en ejecución. Si funciona, descarga y registra las partes cambiadas, actualiza los resolutores y publica el evento de recarga.

Al descargar, quita las suscripciones, libera la UI y los recursos nativos y descarta las instancias y callbacks antiguos. Los propietarios conservan la responsabilidad sobre los nodos Godot, adaptadores de avatares y emisores. El cambio de juego usa el mismo ciclo de vida. Comprueba el arranque y los cambios repetidos.

Implementación en `Core/Mods/HotReload/`, `Core/Mods/Pipeline/ModSetReloader.cs` y `Core/Mods/ModIntegrations.cs`. Las suites `hot_reload` y `resettables` comprueban fallos de compilación y cambios repetidos.
