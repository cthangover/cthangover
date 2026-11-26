# ランタイムで TSCN を読み込む

Cthangover は MOD フォルダや ZIP に含まれる Godot 4 のテキストシーンを生成できます。`IModFileProvider` で読み込み、実行時に対応するノードとリソースを作ります。

## ファイルからノードツリーへ

`TscnScenes.LoadAndBuild("scenes/my_scene.tscn")` を呼びます。`TscnSceneResolver` が MOD 順でパスを解決し、選ばれたファイルを `TscnLexer` と `TscnParser` で解析してパッチを適用します。`SceneBuilder` はリソースとノードツリーを作り、エクスポートされた参照を解決してシグナルをつなぎます。各呼び出しはキャッシュした構築結果から新しいインスタンスを受け取ります。

リソースの項目は MOD からの相対パスを使います。`res://` と `res://mods/<mod>/scenes/...` のようなパスは正規化されます。MOD にシーンがなければネイティブの `PackedScene` にフォールバックできます。パッチ付きのネイティブテキストシーンはランタイムで作ります。利用可能なバイナリの `.scn`、`.escn` はネイティブローダーを使います。

## シーンの構文

例にはルート、スタイルを適用したボタン、スクリプトがあります。クラス名はファイル名に合わせます。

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

| セクションまたは項目 | 実行時の意味 |
|---|---|
| `[gd_scene]` | Godot 4 のテキストシーンヘッダー。`uid` と `load_steps` はエディターメタデータです。 |
| `[ext_resource]` | リソースの型、パス、シーン内 ID。シーンは再帰的に生成します。エクスポートした `PackedScene` はパック済みのシーンを受け取ります。 |
| `[node]` | 名前付きの Godot 型または `instance=ExtResource(...)`。親はルートからの相対パスです。`groups` はグループ、`node_paths` は参照のバインディングです。 |
| `[sub_resource]` | インラインリソース。組み込みのビルダーには `StyleBoxFlat`、`StyleBoxEmpty`、`ShaderMaterial`、`ImageTexture`、`Gradient`、`GradientTexture1D`、`Curve`、`FontFile` があります。 |
| `[connection]` | ルートからの `from`、シグナル、メソッドを指定し、接続先を `to="."` にします。`flags` は任意です。ランタイムパーサーはルート宛ての接続を保持します。バインド・アンバインド引数は対象外です。 |

プロパティには単一値、ノードパス、文字列名、ベクトル、矩形、色、変換、パック配列、`ExtResource(...)`、`SubResource(...)` を指定できます。パーサーが値の記述を保持し、ビルダーが Godot の値に変換します。特殊なリソースや値はゲーム内で確認します。ランタイムは Godot 形式の一部に対応します。

## スクリプトとエントリーポイント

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

コンパイル済み C# への `script = ExtResource(...)` は `ScriptTypeRegistry` で `Godot.Node` の型に解決します。ツリー構築後の処理を指定するには、ルートの `__entry_point` に `ITscnSceneEntryPoint` の実装クラスを書きます。`OnSceneBuilt` はノードパスとシグナルの解決後に呼ばれます。キャッシュから複製される場合があるため、インスタンスごとの処理はノードのライフサイクルに置きます。

## ビルダーを拡張する

MOD で `ISectionParser`、`IPropertyResolver`、`ISubResourceBuilder`、`IExtResourceBuilder` を実装すると拡張できます。アセンブリのコンシューマーが MOD とともに登録し、解除します。パス解決と構築エラーは `TSCN` と `TSCN_BUILD` のログで確認します。

- [シーンパッチ](../../patches/scenes.md)
- [MOD の C# ソース](../../src/)
- [UI ラッパー](../../wrappers/)
