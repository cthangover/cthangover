# Catálogo de mods y repositorios

El juego lee catálogos JSON remotos para encontrar mods y colecciones, compararlos con la instalación local y ofrecer descargas. Se pueden habilitar varios servidores.

## Documento de catálogo

El catálogo tiene una cabecera `catalog`, una lista `mods` y una lista opcional `collections`. Los ID coinciden con `manifest.json`. Las colecciones tienen su propia referencia.

```json
{
  "catalog": { "version": 1, "updated_at": "2026-11-26T00:00:00Z" },
  "mods": [
    {
      "id": "example_mod",
      "name": "Example Mod",
      "version": "0.1.0",
      "categories": ["gameplay", "RPG"],
      "locale": [
        { "lang": "ru", "name": "Мод-пример", "description": "Пример записи каталога." }
      ],
      "downloads": [
        { "version": "0.1.0", "urls": ["https://example.com/mods/example_mod.zip"] }
      ]
    }
  ],
  "collections": []
}
```

| Campos | Función |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `tags` | Metadatos de publicación y etiquetas de búsqueda. |
| `locale` | `locale` usa `lang`, `name` y `description`. Se intenta el idioma pedido, el inglés y la primera entrada antes de recurrir a los campos directos. |
| `categories`, `depends`, `conflicts_with` | Categorías, versiones de dependencias y avisos de conflictos. La primera categoría es principal. |
| `icon_url`, `status`, `min_game_version`, `max_game_version` | URL del icono, estado y límites de compatibilidad. |
| `downloads` | Cada versión puede listar `urls` de servidores espejo, `size_bytes`, `changelog`, `archive_sha256` e `install_sha256`. |

## Versiones e integridad

Para un mismo ID, normalmente se usan los metadatos más recientes y se combinan los servidores espejo por versión. Si dos entradas de una misma versión tienen huellas conocidas distintas, el gestor conserva variantes separadas y marca el conflicto. Una versión posterior es una actualización. Con la misma versión y otra huella local se puede mostrar Modificado localmente.

`archive_sha256` verifica los bytes del ZIP. `install_sha256` verifica rutas y contenido, combinando las huellas por ruta sin distinguir mayúsculas. La configuración incluida pone `.*`, `bin` y `obj` en `catalog_ignore_patterns`. El código solo excluye `.*` por defecto.

## Configurar servidores

Abre Catálogos en Mods y colecciones para añadir, editar o desactivar fuentes. Una dirección sin ruta se amplía a `/v1/catalog`. La lista inicial sale de `catalog_urls` y `catalog_token_files` en `config/mod_config.json`. Al guardarla manda `user://catalog_servers.json`. Actualizar catálogo consulta las fuentes habilitadas.

Para una fuente privada, introduce la clave emitida en el gestor. Tiene 1024 caracteres Base64URL. El cliente usa HTTPS o HTTP de bucle local literal, y envía el bearer solo a la URL configurada, sin redirecciones. Guarda claves nuevas en `user://catalog_keys/` y rutas en la lista. Las entradas privadas y URL temporales permanecen en memoria. La caché pública es `user://catalog_cache.json`.

## Exportar y publicar

Exportar al catálogo crea un archivo y una entrada para un mod local. Publicar un mod o colección puede enviar una copia a un servidor privado si los permisos autorizan una sección. Elige el destino y revisa el consentimiento si aparece. En carpetas de desarrollo puedes guardar las categorías localmente en el manifiesto antes de exportar o publicar.

Para compilar una publicación local, usa `python3 build_mod_releases.py --no-git --only=audio_base`. Crea ZIP reproducibles, entradas por mod y `catalog.json` en `releases/`. `--skip`, `--hosts` y `--out` eligen módulos, servidores espejo y salida. `sync_mods.py` también puede publicar en los remotos configurados.

- [Paquetes de colecciones](../collections/)
- [Metadatos y categorías](../metadata/)
- [Ajustes de catálogo](../configs/mod_config.md)
- [Escáneres de detección](../../resources/scanners/)
