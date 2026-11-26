# プレイリストのJSON仕様

音楽プレイリストの設定形式です。

## 全体の形式

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Ambient",  // Category: Ambient (explore), Combat (battle)
      "MusicNames": ["track1", "track2"]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

新しい曲が必要になると、プレーヤーは無作為に選び、別の曲があれば連続再生を避けます。プレイリストにシャッフルやフェードの設定はありません。

## 各フィールド

| フィールド | 型 | 説明 |
| --- | --- | --- |
| `Scene` | `string` | 対象シーン名。対応する空でないリストがなければ `"default"` を使います。 |
| `MusicType` | `string` | 通常のシーンは `Ambient`、`turn_battle_base` の `Battle` ルートは `Combat` を使います。列挙型には `Force` もあります。標準のルートは `Ambient` または `Combat` を選びます。 |
| `MusicNames` | `string[]` | `music/` からの相対トラックIDで、拡張子を省きます。`.ogg` と `.wav` に対応します。 |

## 既定のリストの例

```jsonc
{
  "Scene": "default",               // Scene name; "default" is the fallback playlist
  "Musics": [
    {
      "MusicType": "Ambient",       // Exploration music
      "MusicNames": [
        "Abyssal Void", "Airborne Melody", "Binary Prelude",
        "Cinders of Dawn", "Melancholic Journey",
        "Nebula Pulse Echoes", "Quantum Archive", "Twilight Interlude"
      ]
    },
    {
      "MusicType": "Combat",        // Battle music — auto-switched by engine
      "MusicNames": [
        "Aura of Decay", "Circuit Dreams II", "Crimson Echoes",
        "Crimson Horizon", "Glass Symphony", "Hex Doom Cart",
        "Iron Resonance", "Iron Resonance II", "Luminous Twilight",
        "Rusty Frequencies", "Skull Resonance", "Venom's Embrace",
        "Empty Save Room"
      ]
    }
  ]
}
```

## 1ファイル内の複数カテゴリ

`MusicType` が異なるグループを同じファイルに定義できます。

```jsonc
// music/playlists/tavern.json — applies to the scene named "tavern"
{
  "Scene": "tavern",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Tavern_Day", "Tavern_Night"] },
    { "MusicType": "Combat", "MusicNames": ["Tavern_Fight_01", "Tavern_Fight_02"] }
  ]
}
```

## シーンとの連携

シーンに入ると `PlaylistFactory.CreatePlaylist(sceneName)` が `Scene` の一致するリストを選び、なければ `"default"` を使います。

```jsonc
{
  "name": "tavern"    // Scene ID — playlists with "Scene": "tavern" apply here
}
```

`defaultAmbient` は `AudioService.PlayAmbient` で環境音をループ再生します。

シナリオの `music <id>` は特定の曲を再生します。

## 切り替えの流れ

1. `PlaylistFactory.CreatePlaylist(sceneName)` がシーンの曲を探し、見つからなければ `"default"` を使います。カスタムルートでは `musicScene` で検索名を指定できます。
2. `SceneRouteRegistry` が種類を決めます。`turn_battle_base` の `Battle` ルートは `Combat` です。戻るシーンでは `Ambient` を使います。
3. 新しいリストの同じ種類に現在の曲があれば、再生を続けます。戦闘終了時には、保存した環境曲の復元を試みます。
4. 同じシーンと `MusicType` では、`PlaylistFactory` が最後に読んだ空でないリストが以前のものを置き換えます。

曲は現在のグループから無作為に選ばれます。

音楽の種類は `Force`、`Combat`、`Ambient`。`MixerType` のバスは `Sounds`、`Musics`、`Ambient` で、音楽は `Musics` を使います。
