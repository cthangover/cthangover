# 音楽とプレイリスト

`.ogg`（Vorbis）か `.wav` の曲を Mod の `music/` に入れます。ID は `music/` からの拡張子なし相対パスです。例えば `music/tavern/theme.ogg` の ID は `tavern/theme` です。

## プレイリストファイル

`music/playlists/` に JSON を作ります。`Scene` に論理シーン ID を指定し、予備のリストには `default` を使います。`MusicType` ごとに `MusicNames` に曲の ID を並べます。次は `music_pack` の既定プレイリストの抜粋です。

```json
{
  "Scene": "default",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Abyssal Void", "Airborne Melody"] },
    { "MusicType": "Combat", "MusicNames": ["Aura of Decay", "Circuit Dreams II"] }
  ]
}
```

`PlaylistFactory.CreatePlaylist(sceneName)` は曲がある場合にシーン固有のリストを使います。それ以外は `default` を使います。選択したシーンの同じ `MusicType` に対し、最後に読み込んだ空でないリストが以前のリストを置き換えます。[プレイリスト形式](playlists/)を参照してください。

通常のシーンは `Ambient` を使います。ルートは `SceneRouteRegistry` で種類を指定でき、`turn_battle_base` は `Battle` に `Combat` を登録します。別のプレイリストを初期化する際、それまでの `Force` は `Ambient` に戻ります。選曲はランダムで、他の曲があれば直前と同じ曲を避けます。

## シナリオコマンド

`music <id>` は背景曲を一つ再生します。シーンのプレイリストの選択は維持されます。`music_pause` で一時停止し、`music_play` で再開します。例は `music_pack` の曲を使います。

```scenario
music "Abyssal Void"
music_pause
music_play
```

シーンの `defaultAmbient` は `sounds/` から個別のループ音を選びます。例えば `"defaultAmbient": "locations/wind"` は `AudioService.PlayAmbient` で再生されます。音楽はシーン名とルートに従います。

## 音楽プレイヤー API `MusicPlayerBehaviour`

`Cthangover.Mods.Audio.MusicPlayerBehaviour`

| メンバー | 動作 |
| --- | --- |
| `IsCanAutoPlay` | シーン変更時の自動選曲と再生を許可します。 |
| `EnabledAutoPlay()` | 自動再生を有効にして再生中の曲を停止し、最後の曲があれば先頭から再生します。 |
| `DisabledAutoPlay()` | 再生位置を保存し、自動再生を無効にして曲を停止します。 |
| `UpdateMusicType(scene)` | シーン名または `GodotSceneType` でリストとカテゴリを更新します。 |
| `PlayMusic(name[, stream][, isLooped])` | 名前で曲を再生するか、渡された `AudioStream` を再生します。`isLooped` は現在使われません。 |
| `PauseMusic()` / `StopMusic()` | 再生中の曲を一時停止または停止します。`PlayMusic()` で保持したストリームを再生します。 |
| `FadeMusic()` | 1 秒待ち、6 秒フェードして停止し、音量を戻します。 |
| `NextSound()` | 現在のカテゴリから別の曲を選びます。 |

戦闘終了時は以前の背景曲を復元しようとします。保存位置が 0.5 秒を超え、`OggPacketParser` で Ogg ストリームを切り出せる場合は対応する位置から再生します。切り出せないときは先頭から再生します。
