# Argumentos de inicio

Coloca los argumentos de la aplicación después del separador `--` de Godot. Escribe una opción como `--clave`. Usa `--clave=valor` para asignarle un valor y pon entre comillas los valores con espacios para que el intérprete entregue cada aparición como un solo argumento.

```shell
godot --path . -- --game=my_game --new --log-file="logs/dev run.log"
```

| Argumentos | Finalidad |
|---|---|
| `--game=<id>`, `--new`, `--load=<slot>` | Selecciona una colección e inicia una partida nueva o carga una ranura |
| `--with-mods=<id,id>`, `--all-mods` | Añade IDs a la selección o carga todos los mods ordinarios instalados |
| `--scene=<name>`, `--frontend` | Solicita una escena lógica o conserva la interfaz del lanzador |
| `--hot-reload`, `--no-hot-reload` | Activa o desactiva la vigilancia de archivos. La desactivación explícita tiene prioridad |
| `--development-control`, `--no-development-control`, `--allow-debug-scripts` | Controla las funciones de [DebugHost](debug-host.md) disponibles al inicio |
| `--run-tests`, `--mod=<id>`, `--test-filter=<pattern>`, `--itest=<id,id>` | Selecciona casos automatizados o suites de integración. `--itest` admite varias apariciones |
| `--with-test-suites`, `--choices=<id,id>`, `--timeout=<seconds>` | Monta suites de pruebas, fija el orden de las respuestas automáticas o el tiempo máximo del controlador |
| `--test-fixtures` | Incluye `tests/fixtures/mods/` como fuente en una ejecución manual. Selecciona la fixture con `--with-mods=<id>` |
| `--resource-atlas`, `--locale-atlas`, `--atlas-out=<path>` | Escribe informes de recursos o localización |
| `--log-file=<path>`, `--wait-for-debugger` | Cambia la ruta de registro u ofrece conectar un depurador antes del arranque |

## Leer argumentos desde C#

`GameLaunchArgs.Startup` es la instantánea original de argumentos del motor y de usuario. `GameLaunchArgs.Current` es la instantánea vigente. `Get<T>()` devuelve el parámetro tipado o su valor predeterminado, `Contains<T>()` comprueba la presencia de un argumento válido y `GetAll<T>()` lee las apariciones repetidas en orden. Para `--log-file`, el argumento de usuario tiene prioridad sobre el del motor.

```csharp
using Cthangover.Core.Games;
using Cthangover.Core.Games.LaunchParameters;

var launch = GameLaunchArgs.Current;
var extraMods = launch.Get<WithModsParameter>().Value;
var startFresh = launch.Contains<NewGameParameter>();
```

Cada definición de `Core/Games/LaunchParameters` incluye `Key`, `Documentation` y `Format`. Su constructor público sin parámetros produce el valor predeterminado. El constructor público que acepta `string` analiza el texto tras `=` o recibe `null` si es una opción sin valor. El tipo determina la forma y validez del valor. Las opciones como `--all-mods` también son parámetros tipados.

## Leer y cambiar la instantánea vigente

`args.read` devuelve los argumentos iniciales del motor y del usuario y los argumentos vigentes de usuario. `args.catalog` lista claves, formatos, propietarios y valores iniciales y vigentes. Pasa `key` para solicitar una definición. `args.set` acepta `arguments`, el nuevo array completo de argumentos de usuario, y valida los valores reconocidos antes de sustituir la instantánea vigente. Incluye cada argumento que deseas conservar. La instantánea inicial y los argumentos del motor siguen disponibles tal como se capturaron. Los componentes que consultan `Current` verán los valores nuevos en su próxima lectura. Los cambios que se comprueban al arrancar, como permitir scripts, requieren un proceso nuevo.
