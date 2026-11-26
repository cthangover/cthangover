# Parches de escenas

Un mod puede modificar la escena `.tscn` de una ruta mediante un parche de escena heredada. El parche enumera los cambios y el motor conserva los demás datos del archivo base seleccionado. Los parches de entidades tienen otro formato. [Parches de entidades](index.md)

## Crear un parche

En Godot, elige Archivo → Nueva escena heredada, selecciona la base y guárdala bajo `patches/scenes/` del mod. La raíz instancia un recurso `PackedScene` cuya ruta identifica el destino. El resolutor reconoce `scenes/menu/main_menu.tscn`, `res://scenes/menu/main_menu.tscn` y `res://mods/<mod>/scenes/menu/main_menu.tscn` como la misma escena.

```ini
[gd_scene format=3]

[ext_resource type="PackedScene" path="res://mods/my_mod/scenes/menu/main_menu.tscn" id="1_target"]

[node name="MainMenuScene" instance=ExtResource("1_target")]
```

## Aplicar las capas

El motor elige primero la base según el orden habitual de sustitución. Aplica los parches en orden de carga de mods y ordena sus rutas dentro de cada mod. Usa prefijos `00-` y `10-` para fijar el orden. Cada capa recibe el resultado de las anteriores.

Por ejemplo, `shell2d_base` aporta `scenes/ui/base_scene.tscn`. El parche de `dialog_base` conecta el script de diálogo e inserta `DialogCanvas` en `Scene` con índice 2. `rpg` depende de `dialog_base` e inserta `RpgWorldHost` en el mismo índice, dejando el mapa debajo del diálogo.

```ini
[gd_scene load_steps=4 format=3]

[ext_resource type="PackedScene" path="res://mods/shell2d_base/scenes/ui/base_scene.tscn" id="1_target"]
[ext_resource type="Script" path="res://mods/dialog_base/src/UI/Executable/ExecutableMainEventChain.cs" id="2_chain"]
[ext_resource type="PackedScene" path="res://scenes/ui/dialog_canvas.tscn" id="3_dialog"]

[node name="BaseScene" instance=ExtResource("1_target")]
script = ExtResource("2_chain")

[node name="DialogCanvas" parent="Scene" index="2" instance=ExtResource("3_dialog")]
```

## Operaciones

Un encabezado con `type=` o `instance=` añade un nodo. Sin ellos modifica una ruta existente. El motor registra y omite una ruta de modificación ausente. Escribe operaciones normales en Godot y añade los metadatos reservados en el `.tscn` para las demás operaciones.

| Operación | Sintaxis |
|---|---|
| Modificar la raíz o una propiedad. | `key = value` |
| Añadir un nodo o una instancia de escena. | `type=` / `instance=ExtResource(...)` |
| Cambiar el script, el orden de hermanos o los grupos. | `script`, `index`, `groups` |
| Añadir o quitar grupos individuales. | `metadata/_patch_add_groups` / `metadata/_patch_remove_groups` |
| Cambiar referencias de nodo exportadas. | `node_paths` / `NodePath(...)` |
| Eliminar un nodo o subrecurso. | `metadata/_patch_delete = true` |
| Eliminar descendientes por patrón de ruta. | `metadata/_patch_delete_nodes` |
| Eliminar propiedades por clave o patrón. | `metadata/_patch_remove` |
| Eliminar conexiones por selector. | `metadata/_patch_remove_connections` |
| Eliminar recursos externos sin uso por ID. | `metadata/_patch_remove_ext_resources` |
| Recoger recursos sin referencias al acabar las capas. | `metadata/_patch_gc = true` |
| Cambiar el punto de entrada en ejecución. | `__entry_point` |

```ini
[node name="TelegramLink" parent="."]
metadata/_patch_delete = true

[node name="LoadBtn" parent="MenuContainer"]
metadata/_patch_remove = PackedStringArray("theme_override_*")
```

Eliminar un nodo quita sus descendientes, las conexiones que tocan el subárbol y sus enlaces `NodePath`. La raíz se conserva. Las rutas empiezan en los hijos de la raíz. `*` coincide con cualquier secuencia, incluso `/`, y `?` con un carácter. Una propiedad eliminada vuelve al valor por defecto de Godot. Las listas se reemplazan completas.

## Conexiones y recursos

Usa `[connection ...]` para añadir una conexión. Usa en `from` una ruta desde la raíz, como `Panel/Button`, y `to="."` para el destino. El analizador en ejecución conserva las conexiones dirigidas a la raíz. El constructor comprueba la señal de origen y el método de destino. Para quitar conexiones usa `_patch_remove_connections` en la raíz del parche. Cada selector requiere `signal` y al menos `from` o `to`. También admite `method` y `flags`. Un campo omitido coincide con cualquier valor.

```ini
[connection signal="pressed" from="MenuContainer/LoadBtn" to="." method="_on_load_pressed"]
```

```ini
[node name="MainMenuScene" instance=ExtResource("1_target")]
metadata/_patch_remove_connections = PackedStringArray(
    "from=MenuContainer/LoadBtn;signal=pressed",
    "to=.;signal=quit"
)
```

El motor reutiliza un recurso externo con el mismo tipo y ruta. Si dos recursos distintos comparten ID, genera un sufijo `_pN` y reescribe las referencias. `_patch_gc` recoge los recursos externos e internos sin uso una vez al terminar todas las capas.

## Depurar la escena resultante

Godot muestra una escena heredada cada vez. Para ver el resultado de varios mods usa `ScenePatchDebug.DumpEffective(scene, label)` y la categoría de registro `TSCN`. Mantén estables las rutas que usan otros mods. El parche se aplica a escenas de texto `.tscn`. Una escena nativa parcheada se construye con el cargador de escenas de ejecución.
