# Cargadores — `IModLoader`

Un cargador abre una entrada encontrada por un escáner. `IsCanProvide(url)` determina si reconoce esa entrada. `CreateProvider` abre el almacenamiento y devuelve un [`IModFileProvider`](../providers/). El proceso de descubrimiento es dueño del proveedor y lo libera si descarta o reemplaza al candidato.

```csharp
public interface IModLoader : IModDiscoveryProvider
{
    IModFileProvider CreateProvider(string url, string modName);
    string GetFallbackModId(string url, string entryName);
}
```

| Cargador integrado | Entrada reconocida | ID alternativo |
| --- | --- | --- |
| `FolderModLoader` | Directorio existente | Nombre del directorio |
| `ZipModLoader` | Extensión `.zip` sin distinguir mayúsculas de minúsculas, salvo en directorios existentes | Nombre de archivo sin extensión |
| `SevenZipModLoader` | Extensión `.7z` sin distinguir mayúsculas de minúsculas, salvo en directorios existentes | Nombre de archivo sin extensión |

El ID alternativo se usa cuando un `manifest.json` legible omite su `id`. Un directorio llamado `example.zip` se abre con el cargador de directorios. Los cargadores ZIP y 7z pueden usar las contraseñas guardadas en `user://archive_passwords.json`. El runtime incluye soporte para archivos comprimidos y funciona sin instalar 7-Zip por separado.

El [registro de descubrimiento](../discovery-registry/) explica cómo se elige un cargador cuando coinciden varios.
