# Núcleo

El núcleo C# en `Core/` arranca la aplicación, compila código en tiempo de ejecución, busca recursos y gestiona escenas, eventos, persistencia, ajustes y diagnóstico. Una colección define el juego seleccionable y su escena inicial. El núcleo ofrece API para que los ensamblados de juego registren sus propios sistemas.

| Guía | Contenido |
|---|---|
| [Argumentos de inicio](launch-arguments.md) | Parámetros tipados, instantánea inicial y cambios en ejecución |
| [DebugHost](debug-host.md) | Transporte local de comandos, diagnóstico y resultados |
| [Memoria y cachés](memory.md) | Colecciones observables, límites de caché y consultas de memoria |
| [Ajustes de pantalla](display-settings.md) | Valores predeterminados, guardados y en ejecución, incluida la escala 3D |
| [Descubrimiento de recursos](/docs/resources/) | Escáneres, cargadores, proveedores y prioridades de las fuentes |
| [Valores de instalación](/docs/mods/configs/game_config) y [configuración del núcleo](/docs/mods/configs/mod_config) | Los dos archivos JSON de la instalación |

## Compilar y ejecutar

Desde la raíz del repositorio, usa **Godot 4.6.3 .NET** y **.NET SDK 10.0.201** o una banda de características estable posterior de .NET 10. El núcleo tiene como destino `net10.0`. Para exportar a escritorio se necesitan las plantillas correspondientes de Godot .NET.

```shell
dotnet build Cthangover.csproj
godot --path .
```

`Cthangover.csproj` compila `Core/**/*.cs`. Al iniciar, Roslyn compila los ensamblados de juego seleccionados y ejecuta los generadores de código de Godot cuando están disponibles. La versión distribuida incluye CLR 10.0.15, el paquete de referencias .NET, el ensamblado de referencia del núcleo con su comprobante de verificación y el generador de Godot. El paquete de referencias permite compilar en ejecución en equipos sin SDK instalado.

## Arranque y recarga

1. `ModBootPipeline.PreparePaths` en el hilo de Godot resuelve las raíces de los mods y las rutas en ejecución.
2. `DiscoverAndCompile` examina las raíces, selecciona los candidatos, resuelve las dependencias y prepara los ensamblados. El lanzador ejecuta esta etapa en un hilo de trabajo.
3. `FinalizeGodotInit` registra los ensamblados, carga recursos y llama a los inicializadores en el hilo de Godot. Al llegar a `Ready` comprueba si debe vigilar cambios para la recarga e instala DebugHost.

Los ensamblados se cargan en contextos que se pueden liberar. Cuando una recarga cambia el conjunto seleccionado, el núcleo anula el registro de los ensamblados afectados y de sus contribuciones antes de liberar sus contextos. Consulta `MODS_COMPILE` para los diagnósticos de compilación y `MODS_REGISTRY` para errores de descubrimiento o manifiestos.

## Caché de compilación

`use_assembly_cache` en `config/mod_config.json` permite reutilizar ensamblados entre arranques. El entorno verifica el ensamblado de referencia del núcleo con el núcleo cargado y el comprobante de compilación. Un cambio solo en la implementación puede seguir usando los artefactos compatibles. Cambiar el ensamblado de referencia invalida los artefactos correspondientes. Si faltan los metadatos o están obsoletos, se usa el identificador de versión del módulo cargado, que invalida la caché cuando cambia el binario. El código fuente, las dependencias y las entradas del compilador también influyen.
