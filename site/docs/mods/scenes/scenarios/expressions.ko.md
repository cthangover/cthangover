# 수치 표현식과 대화 변수

`expressions_base`는 대화, 스키마, 능력치에서 사용하는 공통 파서를 제공합니다. 비주얼 노벨에서도 계산할 수 있습니다.

```scenario
include_syntax: explicit-v1
---
set money=rnd(3,5)
cset total "1+2+${money}"
ptext "You found ${money} coins."
action item.add id=money/coin count=${money}
end
```

`.scenario` 파일에서 `include_syntax: explicit-v1`은 `${money}`를 실행 시점의 변수로 유지합니다. 마지막 액션에는 `items_base`와 해당 아이템을 정의한 콘텐츠도 필요합니다. 무작위 값은 한 번만 계산하며 번역된 `ptext`와 액션 매개변수에 재사용합니다.

| 할당 | 결과 |
| --- | --- |
| `set name value` | 문자열 그대로 |
| `set name=expression` | 계산한 수치 |
| `cset name expression` / `cset name=expression` | 계산한 수치 |
| `set name = value` | 계산하려면 `set name=value`를 사용 |

공백이 있는 식은 따옴표로 묶으세요. 변수 이름의 대소문자를 구분합니다. 변수는 현재 실행에 속하고 조건에서 읽는 영구 상태는 `flag`로 저장합니다. 동시에 실행되는 배경 시나리오는 별도 딕셔너리를 사용합니다.

## 문법과 오류

소수점은 마침표입니다. 산술은 `+ - * / % ^`, 괄호, 단항 부호를 지원합니다. 비교에는 `< <= > >= == !=`를 사용합니다. 불리언 결과는 0/1이며 `! && ||`로 조합합니다. 엄격한 대화 할당에서는 `condition ? yes : no`와 `if(condition, yes, no)`가 선택한 분기만 평가합니다. 곱셈이 덧셈보다 먼저이고 거듭제곱은 오른쪽 결합입니다. `-2^2`는 −4입니다.

함수는 `min`, `max`, `abs`, `floor`, `ceil`, `round`, `sqrt`, `clamp`, `rnd`, `rand`, `chance`입니다. `rnd(a,b)`는 정렬된 `Int32` 정수 경계를 요구하고 양 끝을 포함합니다. `rand`는 기존 공식처럼 경계를 정렬하고 안쪽으로 반올림합니다. `chance(p)`는 확률을 백분율로 받습니다. 정수만 받는 동작에 전달하기 전에는 소수 값을 반올림하세요.

정의되지 않거나 숫자가 아닌 변수, 0으로 나누기, 잘못된 인수, 유한하지 않은 값은 의존 동작이 시작되기 전에 대화를 멈춥니다. 진단에 파일과 줄이 표시되고 이전 값이 유지됩니다. 수치 `${name}`은 값만 읽어 표현식 구문을 삽입하지 않습니다. 검증기 및 팔레트의 구문 검사는 난수를 쓰지 않습니다.

능력치 공식에서는 기존처럼 알 수 없는 변수와 0으로 나누기가 0이 됩니다. 대화 할당은 같은 구문을 더 엄격하게 평가합니다.

## 언어 확장

`expressions_base`에 의존하는 모드는 `IExpressionFunctionStrategy`, `IExpressionBinaryStrategy`, `IExpressionUnaryStrategy`의 매개변수 없는 공개 구현을 제공할 수 있습니다. 함수는 이름과 인수 범위(`MaxArguments = -1`은 무제한)를 선언하고 `context.Value`와 `context.Random`을 사용합니다. 연산자는 기호와 1~100의 우선순위를 선언하며 이항 연산자는 오른쪽 결합을 지정할 수 있습니다. 먼저 등록한 이름이 유지됩니다. 언로드하면 전략을 제거하고 파서 캐시를 무효화합니다.

`Cthangover.Mods.Stats.Formulas` API는 기존 소스와 호환됩니다. 구현과 예시는 `mods/expressions_base/src/`와 모드 안내서를 참고하세요.
