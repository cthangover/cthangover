# Inicio, pruebas y diagnóstico

Usa Godot 4.6.3 .NET y .NET SDK 10.0.201 o una banda estable posterior de SDK 10. `dotnet build Cthangover.csproj` compila el núcleo. Roslyn compila `mods/` durante la ejecución, así que revisa también su registro.

## Elegir un juego o escena

Pasa los argumentos de usuario de Godot después de `--`.

```text
godot --path . -- --game=novel_template --new
godot --path . -- --game=rpg_plus --load=slot_1
godot --path . -- --game=junior_reaper_paper_grief --new
godot --path . -- --game=rpg_plus --new --with-mods=rpg_object_editor --studio
```

| Argumento | Efecto |
| --- | --- |
| `--game=<collection_id>` | Cargar la colección y entrar en su juego. |
| `--new`, `--load=<slot>` | Empezar una partida nueva o cargar una ranura. Una partida nueva es la opción predeterminada. |
| `--with-mods=a,b` | Añadir los mods indicados y sus dependencias obligatorias durante esta ejecución. |
| `--all-mods` | Cargar todos los mods normales instalados, excluyendo fixtures y suites inactivas. |
| `--frontend` | Cargar los mods del menú salvo que se seleccione un juego explícito o todos los mods. |
| `--scene=<logical_id>` | Ir a una escena lógica después de iniciar. Un ID desconocido registra un error y conserva el comportamiento normal del lanzador. |
| `--tile-renderer=topdown` / `isometric` | Cambiar el renderizador de teselas de la colección. |
| `--studio` | Abrir Scenario Studio si está disponible. |
| `--hot-reload`, `--no-hot-reload` | Cambiar la política predeterminada de vigilancia de archivos. |
| `--wait-for-debugger` | Mostrar el diálogo para adjuntar el depurador antes de iniciar. |

El orden de selección es `--all-mods`, `--game=`, `--frontend` y, con opciones de desarrollo como `--scene=`, `--itest=` y `--run-tests`, todos los mods. Sin esas opciones se carga solo el menú. Para cargar una escena nativa, pasa el `.tscn` como argumento posicional de escena principal de Godot.

## Ejecutor unificado

```text
dotnet run --project tests/Cthangover.TestRunner -- --list
dotnet run --project tests/Cthangover.TestRunner -- --test unit --filter <VSTest-expression>
dotnet run --project tests/Cthangover.TestRunner -- --mod <id> --filter <pattern>
dotnet run --project tests/Cthangover.TestRunner -- --test resource_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test locale_atlas
dotnet run --project tests/Cthangover.TestRunner -- --test coverage
```

Sin selector se ejecuta la suite predeterminada de `tests/tests.manifest.json`. Las entradas con `requiresExplicitSelection: true` necesitan su ID exacto. `--no-build` verifica los artefactos de compilación existentes. Consulta informes y registros en `tests/artifacts/runs/<run-id>/`. El código 0 indica éxito.

Las pruebas xUnit están en `tests/Cthangover.Tests`. Las pruebas de mods en `test_sources` forman un ensamblado separado. Ejecútalas con `--run-tests [--mod=<id>]`. Las suites GUI de `test_suites` se montan como `<host>__<suite>` al coincidir un prefijo de activación o al usar `--with-test-suites`. Para un fixture de `tests/fixtures/mods/`, usa `--test-fixtures` y `--with-mods=<id>`. Las pruebas de ventana requieren un renderizador y una pantalla.

En el entorno compartido `/workspace`, ejecuta suites completas y trabajos pesados en el host Windows con `hostserver/client.py action`. Indica `--description-ru`, espera con `action-status <id> --wait` y revisa el código y los registros. En el contenedor ejecuta una sola prueba o componente. Consulta `/workspace/AGENTS.md` y `/workspace/hostserver/README.md`.

## Reproducción automática y capturas

`--choices=0,1 --timeout=30` activa `dialog_base__autoplay` para avanzar el diálogo y elegir las respuestas por índice. `--dialogs=N` termina después de N diálogos en juegos con un centro de actividad continuo. Revisa `[TEST_RESULT]`, errores y registros de compilación.

Usa un juego con `--itest=doc_shots --doc-steps=<file> --shots=<directory>` para activar `dialog_base__doc_shots`. Puede cambiar de escena, operar paneles, enviar entradas y guardar fotogramas. `cthangover_game__site_shots` y `site/make-shots.ps1` preparan las imágenes del sitio. Guarda las capturas originales y el análisis fuera de los repositorios de mods.

## Validador y atlas

`validator` comprueba referencias de datos y escenarios, esquemas, condiciones y parámetros desconocidos. `resource_atlas` detecta recursos sin dependencia transitiva, proveedores en conflicto y parches sin dependencia. Escanea scripts de eventos de mapa y enlaces de teletransporte. Si falta un proveedor, emite un aviso.

`locale_atlas` relaciona declaraciones y usos de texto. Las claves no declaradas, los textos o codificaciones inválidos y las declaraciones contradictorias son errores. Si falta una traducción, se muestra un aviso y se usa el texto alternativo. El editor de localización lee el informe y escribe en los archivos del mod propietario.

Los comandos directos `--resource-atlas` y `--locale-atlas` guardan informes y salen. Añade `--with-test-suites` para incluir recursos de prueba inactivos.

## Color de las capturas

Conserva el renderizador normal y `rendering/viewport/hdr_2d=true`. Usa `Cthangover.Mods.Interface.View.ViewportCapture.SavePng(viewport, path)` o `Take(viewport)`, liberando la imagen devuelta por `Take`. El auxiliar convierte RGB lineal de HDR 2D a sRGB antes de cuantizar a 8 bits. Omite la conversión cuando Compatibility ya devuelve color codificado. `Convert(Rgba8)` por sí solo no convierte el color. Verifica un fotograma antes de una serie.
