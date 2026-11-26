# 数值表达式和对话变量

`expressions_base` 提供共享解析器，供对话、架构与属性系统使用。视觉小说也可以执行算术。

```scenario
include_syntax: explicit-v1
---
set money=rnd(3,5)
cset total "1+2+${money}"
ptext "You found ${money} coins."
action item.add id=money/coin count=${money}
end
```

在 `.scenario` 文件中，`include_syntax: explicit-v1` 将 `${money}` 保留为运行时变量。最后一个动作还需要 `items_base` 以及定义该物品的内容。随机值只计算一次，译文中的 `ptext` 和动作参数会复用该值。

| 赋值 | 结果 |
| --- | --- |
| `set name value` | 字面字符串 |
| `set name=expression` | 计算出的数字 |
| `cset name expression` / `cset name=expression` | 计算出的数字 |
| `set name = value` | 计算时使用 `set name=value` |

含空格的表达式要加引号。变量区分大小写，属于当前执行。条件读取的持久状态请用 `flag`。每个并行背景执行都有自己的变量字典。

## 语法和错误

小数使用点号。算术支持 `+ - * / % ^`、括号和一元符号。比较使用 `< <= > >= == !=`。逻辑结果为 0 或 1，可用 `! && ||` 组合。在严格对话赋值中，`condition ? yes : no` 和 `if(condition, yes, no)` 只计算选中的分支。乘法先于加法，幂运算右结合，`-2^2` 为 −4。

函数有 `min`、`max`、`abs`、`floor`、`ceil`、`round`、`sqrt`、`clamp`、`rnd`、`rand`、`chance`。`rnd(a,b)` 要求有序 `Int32` 整数边界并包含两端。`rand` 沿用旧公式行为，对边界排序后向内取整。`chance(p)` 使用百分比。为只接受整数的动作传入结果前请先取整。

若变量未定义或非数字、除数为零、参数不合法或结果不有限，执行会在依赖动作之前停止。诊断指出文件和行，变量旧值保留。`${name}` 仅获取数值，不插入表达式语法。验证器和命令面板的语法检查不消耗随机数。

属性公式保留宽松行为，未知变量或除以零都得到零。对话使用同一语法，但检查更严格。

## 扩展语言

依赖 `expressions_base` 的模组可公开实现 `IExpressionFunctionStrategy`、`IExpressionBinaryStrategy`、`IExpressionUnaryStrategy`，构造函数无参数。函数声明名称和参数个数范围（`MaxArguments = -1` 表示不限），使用 `context.Value` 和 `context.Random`。运算符声明符号和 1–100 优先级。二元运算符可右结合。名称由最先注册的实现占用。卸载移除策略，并使解析缓存失效。

`Cthangover.Mods.Stats.Formulas` API 保持源码兼容。实现和示例见 `mods/expressions_base/src/` 以及模组指南。
