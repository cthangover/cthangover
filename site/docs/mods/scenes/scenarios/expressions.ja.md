# 数式と会話変数

`expressions_base` は会話、スキーマ、能力値で使う共通パーサーを提供します。ビジュアルノベルでも計算できます。

```scenario
include_syntax: explicit-v1
---
set money=rnd(3,5)
cset total "1+2+${money}"
ptext "You found ${money} coins."
action item.add id=money/coin count=${money}
end
```

`.scenario` ファイルでは、`include_syntax: explicit-v1` により `${money}` が実行時の変数として残ります。最後のアクションには `items_base` とアイテムを定義するコンテンツも必要です。乱数は一度だけ計算し、翻訳済みの `ptext` やアクションの引数で再利用します。

| 代入 | 結果 |
| --- | --- |
| `set name value` | そのままの文字列 |
| `set name=expression` | 計算結果 |
| `cset name expression` / `cset name=expression` | 計算結果 |
| `set name = value` | 計算するときは `set name=value` を使う |

空白を含む式は引用符で囲みます。名前の大文字小文字は区別されます。変数は現在の実行に属し、条件から読む永続状態には `flag` を使います。並行する背景実行には個別の変数辞書があります。

## 構文とエラー

小数点にはピリオドを使います。算術演算は `+ - * / % ^`、括弧と単項符号に対応します。比較は `< <= > >= == !=` を使います。真偽値は0と1で、`! && ||` で組み合わせます。厳密な会話代入では `condition ? yes : no` と `if(condition, yes, no)` の選択された分岐だけを評価します。乗算は加算より先、累乗は右結合で、`-2^2` は−4です。

関数は `min`、`max`、`abs`、`floor`、`ceil`、`round`、`sqrt`、`clamp`、`rnd`、`rand`、`chance` です。`rnd(a,b)` は順序付きの `Int32` 整数範囲で両端を含みます。`rand` は値を並べ替えて内側に丸める従来の動作を保ちます。`chance(p)` は確率をパーセントで受け取ります。整数専用のアクションに渡す前に端数を丸めます。

未定義・非数値の変数、0除算、不正な引数、有限でない結果では後続処理の前に会話を停止します。診断にはファイルと行が出て、以前の値が保たれます。`${name}` は数値を読み取り、構文を差し込みません。バリデーターやパレットの構文検査は乱数を消費しません。

能力値の式は従来どおり未知の変数や0除算を0として扱います。会話代入は同じ構文で厳密に評価します。

## 言語を拡張する

`expressions_base` に依存するModで `IExpressionFunctionStrategy`、`IExpressionBinaryStrategy`、`IExpressionUnaryStrategy` を公開の引数なしクラスに実装できます。関数は名前と引数数の範囲（`MaxArguments = -1` は無制限）を指定し、`context.Value` と `context.Random` を使います。演算子は記号と1～100の優先度を持ち、二項演算子は右結合も指定できます。名前は先の登録が優先されます。アンロードで方式を削除し、解析キャッシュを無効化します。

既存の `Cthangover.Mods.Stats.Formulas` API はソース互換です。実装と例は `mods/expressions_base/src/` とModのガイドにあります。
