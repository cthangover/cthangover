# プレイリストのJSON仕様

音楽プレイリストの設定形式です。

## 全体の形式

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Force | Combat | Ambient",  // Category: Ambient (explore), Combat (battle), Force (transient)
      "MusicNames": ["track1", "track2", "..."]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

次の曲は無作為に選ばれます。シャッフル設定はなく、フェードはコードで処理されます。

## 各フィールド

| フィールド | 型 | 説明 |
| --- | --- | --- |
| `Scene` | `string` | 対象シーン名。対応する空でないリストがなければ `"default"` を使います。 |
| `MusicType` | `string` | `Ambient` は探索、`Combat` は戦闘、`Force` は一時的な強制再生です。シーンルートで種類を決め、戦闘ルートは `turn_battle_base` が登録します。通常のシーンは `Ambient` です。 |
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
  "name": "town_tavern"    // Scene ID — playlists with "Scene": "town_tavern" apply here
}
```

`defaultAmbient` は `AudioService.PlayAmbient` で環境音をループ再生します。

シナリオの `music <id>` は特定の曲を再生します。

## 切り替えの流れ

1. シーンに入ると `PlaylistFactory.CreatePlaylist(sceneName)` がそのリストか `"default"` を選びます。通常のシーンは `Ambient` で始まります。
2. `SceneRouteRegistry` が種類を決めます。`turn_battle_base` の `Battle` ルートは `Combat` です。戻るシーンでは `Ambient` を使います。
3. シーン切り替えでリストが変わり、フェードはコードで処理します。
4. 同じシーンと `MusicType` では、`PlaylistFactory` が最後に読んだ空でないリストが以前のものを置き換えます。

曲は現在のグループから無作為に選ばれます。

音楽の種類は `Force`、`Combat`、`Ambient`。`MixerType` のバスは `Sounds`、`Musics`、`Ambient` で、音楽は `Musics` を使います。
