# Cargar escenas TSCN en ejecución

Cthangover puede instanciar escenas de texto de Godot 4 incluidas en carpetas de mods y ZIP. El cargador las lee con `IModFileProvider` y construye los nodos y recursos compatibles en ejecución.

## Del archivo al árbol de nodos

Usa `TscnScenes.LoadAndBuild("scenes/my_scene.tscn")`. `TscnSceneResolver` resuelve la ruta en orden de mods, lee el archivo elegido, lo analiza con `TscnLexer` y `TscnParser` y aplica parches. `SceneBuilder` crea recursos y nodos, resuelve referencias exportadas y conecta señales. Cada llamada recibe una instancia nueva de la compilación en caché.

Usa rutas relativas al mod para los recursos. El cargador normaliza `res://` y rutas como `res://mods/<mod>/scenes/...`. Si ningún mod proporciona la escena, permite cargar un `PackedScene` nativo. Las escenas de texto nativas con parches pasan por el constructor en ejecución. Los binarios `.scn` y `.escn` usan el cargador nativo cuando están disponibles.

## Sintaxis de la escena

El ejemplo combina una raíz, un botón con estilo y un script. Haz coincidir el nombre de clase con el del archivo.

```ini
[gd_scene format=3]

[ext_resource type="Script" path="src/MyPanel.cs" id="1_script"]

[node name="MyPanel" type="Control"]
script = ExtResource("1_script")

[node name="StartButton" type="Button" parent="."]
text = "Start"
theme_override_font_sizes/font_size = 18

[connection signal="pressed" from="StartButton" to="." method="OnStart"]
```

| Sección o campo | Sentido en ejecución |
|---|---|
| `[gd_scene]` | Cabecera de escena de texto de Godot 4. `uid` y `load_steps` son metadatos del editor. |
| `[ext_resource]` | Tipo, ruta e ID local. Las escenas se instancian de forma recursiva. Una propiedad exportada `PackedScene` recibe una escena empaquetada. |
| `[node]` | Tipo Godot con nombre o `instance=ExtResource(...)`. La ruta del padre parte de la raíz. `groups` registra grupos y `node_paths` declara vínculos exportados. |
| `[sub_resource]` | Recurso interno. Hay constructores para `StyleBoxFlat`, `StyleBoxEmpty`, `ShaderMaterial`, `ImageTexture`, `Gradient`, `GradientTexture1D`, `Curve` y `FontFile`. |
| `[connection]` | Incluye `from` relativo a la raíz, señal y método, con `to="."` como destino. `flags` es opcional. El analizador conserva destinos que apuntan a la raíz. Los argumentos de vinculación y desvinculación quedan fuera del formato. |

Los valores incluyen escalares, rutas, nombres, vectores, rectángulos, colores, transformaciones, listas empaquetadas, `ExtResource(...)` y `SubResource(...)`. El analizador guarda descripciones y el constructor las convierte en valores Godot. Comprueba recursos o propiedades inusuales durante el juego. Se implementa un subconjunto del formato completo.

## Scripts y puntos de entrada

```csharp
using Godot;

public partial class MyPanel : Control
{
    public void OnStart()
    {
        GetNode<Button>("StartButton").Disabled = true;
    }
}
```

Una referencia `script = ExtResource(...)` a C# compilado permite que `ScriptTypeRegistry` encuentre un tipo `Godot.Node`. Para un método tras construir el árbol, fija `__entry_point` en la raíz con una clase `ITscnSceneEntryPoint`. `OnSceneBuilt` se llama después de resolver rutas y señales. El cargador puede duplicar un árbol en caché. Usa el ciclo de vida de los nodos para lo que deba ejecutarse en cada instancia.

## Ampliar el constructor

Implementa `ISectionParser`, `IPropertyResolver`, `ISubResourceBuilder` o `IExtResourceBuilder` en un mod. Los consumidores del ensamblado registran y retiran las implementaciones durante la carga y descarga. Consulta `TSCN` y `TSCN_BUILD` para diagnósticos de rutas y construcción.

- [Parches de escenas](../../patches/scenes.md)
- [Código fuente C# en mods](../../src/)
- [Envoltorios de interfaz](../../wrappers/)
