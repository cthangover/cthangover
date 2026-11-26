# Crear una herramienta

Declara dependencias de `tools_base>=0.1.0` y `ui_base>=0.1.0` e incluye los `.cs` en `sources`. Define tres clases en archivos separados. La ventana se abre desde la barra de herramientas del juego.

## 1. Proveedor — `IToolProvider`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolProvider : IToolProvider
    {
        public string Id => "my_tool";
        public string LocaleKey => "tools/my_tool/title";
        public Window CreateWindow() => new MyToolWindow();

    }
}
```

## 2. Ventana basada en `ToolWindow`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public partial class MyToolWindow : ToolWindow
    {
        public MyToolWindow() : base("tools/my_tool/title")
        {
            var root = CreateFillContainer();
            AddChild(root);

            var toolbar = CreateToolbar();
            root.AddChild(toolbar);

            var closeBtn = new Button { Text = TranslationServer.Translate("tools/my_tool/close") };
            closeBtn.Pressed += () => QueueFree();
            toolbar.AddChild(closeBtn);
        }
    }
}
```

## 3. Botón de la barra — `IToolBoxButton`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolBoxButton : IToolBoxButton
    {
        public string ToolId => "my_tool";
        public string IconPath => "";
        public string LocaleKey => "tools/my_tool/title";
        public bool IsVisible() => true;
    }
}
```

## 4. Añadir claves de traducción

Incluye estas líneas en `locale/ui_en.properties` de tu mod.

```properties
tools/my_tool/title = My Custom Tool
tools/my_tool/close = Close
```

## Comprobar el registro

| Paso | Acción |
| --- | --- |
| 1 | Crea un `IToolProvider` con `Id` único. |
| 2 | Crea una subclase `ToolWindow` y monta la UI con `CreateFillContainer` y `CreateToolbar`. |
| 3 | Añade `IToolBoxButton` a la lista de herramientas. |
| 4 | Define las claves en `locale/ui_en.properties`. |
| 5 | Incluye los nuevos `.cs` en `sources` de `manifest.json`. |

El motor encuentra el proveedor y el botón por reflexión al cargar el ensamblado.

## Claves comunes

| Clave | Uso |
| --- | --- |
| `tools/unsaved_title` | Título del diálogo de cambios sin guardar |
| `tools/unsaved_text` | Texto del diálogo de cambios sin guardar |

Las claves `tools/<tool_id>/...` se guardan en los archivos de localización del mod de la herramienta.

## También

- [C# en mods](../src/) — compilación y arranque.
- [Escenas](../scenes/) — ciclo de vida y conexión de herramientas.
- [Objetos interactivos](../interactives/) — definiciones que crea `interactive_editor`.
- [Localización](../locale/) — archivos `.properties` de la interfaz.
