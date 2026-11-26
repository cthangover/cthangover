# シーンパッチ

MOD は継承シーン形式のパッチで、指定したパスの `.tscn` を変更できます。パッチに変更点を書き、残りのデータは最終的に選ばれたベースシーンから取得します。エンティティパッチは別の形式です。 [エンティティパッチ](index.md)

## パッチを作る

Godot で「ファイル → 新規継承シーン」を選び、ベースを指定して MOD の `patches/scenes/` 以下に保存します。ルートは `PackedScene` をインスタンス化し、そのリソースパスが対象を指します。`scenes/menu/main_menu.tscn`、`res://scenes/menu/main_menu.tscn`、`res://mods/<mod>/scenes/menu/main_menu.tscn` は同じ対象を表します。

```ini
[gd_scene format=3]

[ext_resource type="PackedScene" path="res://mods/my_mod/scenes/menu/main_menu.tscn" id="1_target"]

[node name="MainMenuScene" instance=ExtResource("1_target")]
```

## 適用順

ランタイムは通常の上書き順でベースシーンを決め、MOD の読み込み順でパッチを適用します。同じ MOD の中ではファイルパス順です。順序を指定するには `00-`、`10-` のような接頭辞を使います。各レイヤーは前のレイヤーの結果に適用されます。

例として `shell2d_base` は `scenes/ui/base_scene.tscn` を提供します。`dialog_base` のパッチは会話スクリプトを付け、`Scene` のインデックス 2 に `DialogCanvas` を挿入します。`rpg` は `dialog_base` に依存し、同じインデックスに `RpgWorldHost` を挿入するため、タイルワールドが会話より下になります。

```ini
[gd_scene load_steps=4 format=3]

[ext_resource type="PackedScene" path="res://mods/shell2d_base/scenes/ui/base_scene.tscn" id="1_target"]
[ext_resource type="Script" path="res://mods/dialog_base/src/UI/Executable/ExecutableMainEventChain.cs" id="2_chain"]
[ext_resource type="PackedScene" path="res://scenes/ui/dialog_canvas.tscn" id="3_dialog"]

[node name="BaseScene" instance=ExtResource("1_target")]
script = ExtResource("2_chain")

[node name="DialogCanvas" parent="Scene" index="2" instance=ExtResource("3_dialog")]
```

## 操作

ノード見出しに `type=` または `instance=` があればノードを追加します。両方省くと既存パスを上書きします。対象パスがなければランタイムがログに出して処理を飛ばします。通常の操作は Godot で編集し、残りの操作は `.tscn` の予約メタデータで記述します。

| 操作 | 書き方 |
|---|---|
| ルートまたはプロパティを上書きする。 | `key = value` |
| ノードまたはシーンのインスタンスを追加する。 | `type=` / `instance=ExtResource(...)` |
| スクリプト、兄弟ノード順、グループを変更する。 | `script`, `index`, `groups` |
| 個別のグループ名を追加または削除する。 | `metadata/_patch_add_groups` / `metadata/_patch_remove_groups` |
| エクスポートしたノード参照を変更する。 | `node_paths` / `NodePath(...)` |
| ノードまたはサブリソースを削除する。 | `metadata/_patch_delete = true` |
| パスのパターンに一致する子孫を削除する。 | `metadata/_patch_delete_nodes` |
| キーまたはパターンでプロパティを削除する。 | `metadata/_patch_remove` |
| セレクターで接続を削除する。 | `metadata/_patch_remove_connections` |
| 未使用の外部リソースを ID で削除する。 | `metadata/_patch_remove_ext_resources` |
| 全レイヤーの後に参照されないリソースを回収する。 | `metadata/_patch_gc = true` |
| 実行時のエントリーポイントを変更する。 | `__entry_point` |

```ini
[node name="TelegramLink" parent="."]
metadata/_patch_delete = true

[node name="LoadBtn" parent="MenuContainer"]
metadata/_patch_remove = PackedStringArray("theme_override_*")
```

ノードを削除すると子孫、関係する接続、サブツリーを指す `NodePath` 参照も削除します。シーンルートは残ります。パスはルートの子から始まります。`*` は `/` を含む任意の並び、`?` は一文字に一致します。削除したプロパティには Godot の既定値が適用されます。配列は全体を置き換えます。

## 接続とリソース

接続は通常の `[connection ...]` セクションで追加します。`from` には `Panel/Button` のようなルートからの相対パスを使い、接続先には `to="."` を指定します。ランタイムのパーサーはルートを接続先とする行を保持します。ビルダーはシグナルと接続先のメソッドを検証します。削除にはパッチのルートに `_patch_remove_connections` を設定します。セレクターには `signal` と `from` または `to` が必須で、`method` と `flags` も使えます。省略したフィールドは任意の値に一致します。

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

外部リソースの型とパスが同じなら再利用します。別のリソースと ID が衝突した場合は `_pN` を付けて参照を書き換えます。`_patch_gc` は全レイヤーを適用した後に未使用の外部リソースとサブリソースを一度だけ回収します。

## 適用後のシーンを確認する

Godot エディターは個別の継承シーンを表示します。複数 MOD の適用結果を見るには `ScenePatchDebug.DumpEffective(scene, label)` と `TSCN` ログカテゴリを使います。他の MOD が参照するパスは維持します。パッチはテキストの `.tscn` が対象です。パッチを適用したネイティブシーンはランタイムのビルダーを通ります。
