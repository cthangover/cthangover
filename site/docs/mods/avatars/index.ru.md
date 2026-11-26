# Аватары в диалогах

Портреты героев в диалогах размещаются параметрами `first=` слева и `second=` справа. Слева обычно игрок, справа собеседник.

О группах пресетов и сборке изображений из прозрачных PNG см. [Логические аватары и PNG-слои](layers.md). Этот API работает отдельно от диалоговых портретов.

## Структура каталогов

```filestree
avatars/
└── {character_name}/
    └── {expression}.png
```

## Пример из игры: Мураками

Файлы из `mods/cthangover_murakami/avatars/murakami/`.

```filestree
murakami/
├── normal_1.png      # neutral expression
├── normal_2.png      # neutral variant
├── fear_1.png        # scared
└── fear_2.png        # terrified
```

Каталог констант `Avatars.cs` содержит и `murakami/normal_3`. В DSL выражение задаётся как `<character>/<expression>` без `.png`.

## Портреты в сценариях

Портрет задаётся в строке `text`.

```scenario
text "- Help me..." key=murakami/help second=murakami/fear_1
text "- What are you doing here alone?" key=murakami/alone first=marao/think
```

- `first=` — реплика слева, обычно игрок.
- `second=` — реплика справа, обычно НПС.
- Значение имеет вид `{character}/{expression}` без `.png`.

## Добавление набора портретов

1. Создайте `avatars/{character_name}/` в моде.
2. Добавьте PNG для нужных выражений.
3. Поле `Image` в JSON персонажа задаёт картинку на его панели. Диалог подбирает портреты по параметрам строки.

   ```jsonc
   {
     "Id": "Murakami",                                        // Unique character identifier
     "Image": "characters/player/murakami"                    // Base path to character textures
   }
   ```

4. Укажите `first=murakami/normal_1` или `second=murakami/fear_1`.

## Несколько персонажей

Один и тот же формат имён подходит всем персонажам.

```filestree
avatars/
├── marao/
│   ├── sad.png
│   ├── smile.png
│   └── think.png
└── murakami/
    ├── normal_1.png
    ├── normal_2.png
    ├── fear_1.png
    └── fear_2.png
```

Список констант и файлы могут различаться. В `Avatars.cs` перечислены также `angry`, `what` и `relax` Марао и `normal_3` Мураками. У Марао `sad` есть в файлах, но отсутствует в списке. Проверяйте каталог `avatars/` нужного мода.

## Формат файлов

- PNG с прозрачностью.
- Размер подбирается под диалог. Допустимы прямоугольные изображения произвольного размера.
- Имена в нижнем регистре, слова разделяются `_`, например `fear_1` и `very_happy`.
- При чтении сценария движок ищет `avatars/{character}/{expression}.png` по значению без расширения.
