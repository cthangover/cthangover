# 会話の立ち絵

会話の立ち絵は `first=` が左、`second=` が右です。通常は左がプレイヤー、右が相手です。

プリセットのグループ化や透過PNGの合成については[論理アバターとPNGレイヤー](layers.md)を参照してください。このAPIは会話の立ち絵とは別に動作します。

## ディレクトリ構成

```filestree
avatars/
└── {character_name}/
    └── {expression}.png
```

## ゲーム内の例：ムラカミ

`mods/cthangover_murakami/avatars/murakami/` のファイルです。

```filestree
murakami/
├── normal_1.png      # neutral expression
├── normal_2.png      # neutral variant
├── fear_1.png        # scared
└── fear_2.png        # terrified
```

定数一覧の `Avatars.cs` には `murakami/normal_3` もあります。`first=` と `second=` では `<character>/<expression>` を指定し、`.png` は省略します。

## シナリオで使う

`text` コマンドで立ち絵を指定します。

```scenario
text "- Help me..." key=murakami/help second=murakami/fear_1
text "- What are you doing here alone?" key=murakami/alone first=marao/think
```

- `first=` は左の話者（通常はプレイヤー）。
- `second=` は右の話者（通常はNPC）。
- 値は `{character}/{expression}` で、`.png` は付けません。

## 立ち絵セットを追加する

1. Modに `avatars/{character_name}/` を作ります。
2. 表情ごとにPNGを追加します。
3. キャラクターJSONの `Image` はキャラクターパネル用です。会話では行ごとに立ち絵を指定します。

   ```jsonc
   {
     "Id": "Murakami",                                        // Unique character identifier
     "Image": "characters/player/murakami"                    // Base path to character textures
   }
   ```

4. シナリオで `first=murakami/normal_1` や `second=murakami/fear_1` を使います。

## 複数のキャラクター

どのキャラクターでも表情の命名規則は同じです。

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

`Avatars.cs` と実際のファイルは一致しない場合があります。定数一覧にはMaraoの `angry`、`what`、`relax` と、ムラカミの `normal_3` もあります。Maraoの `sad` はファイルのみです。使用できる表情はModの `avatars/` を確認してください。

## ファイル形式

- 透過PNGを使用します。
- 会話の配置に合わせて寸法を選べます。長方形で任意のサイズを使えます。
- 小文字を使い、複数の単語は `_` で区切ります（`fear_1`、`very_happy`）。
- エンジンは拡張子を省いた指定を `avatars/{character}/{expression}.png` として解決します。
