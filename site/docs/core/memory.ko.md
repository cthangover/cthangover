# 메모리와 캐시

`ModMemoryService.Shared`는 프로세스 전체 .NET 힙의 지표와 이름으로 명시적으로 등록된 저장소의 지표를 보고합니다. 각 저장소는 로드 세대에 속합니다. 커널 저장소의 소유자 ID는 `__core__`입니다. 레지스트리는 약한 참조를 보관하고 언로드할 때 범위를 제거합니다. 소유자는 강한 참조를 보관하고 데이터 무효화와 소유 리소스 해제를 담당합니다.

| API | 용도 |
|---|---|
| `IStorageMetrics` | 개수와 선택적인 비용 추정치를 보고합니다. `ReadPreview`는 항목을 독립된 텍스트로 표현할 수 있습니다 |
| `ICache` | 재구성할 수 있는 데이터를 위해 지표 인터페이스에 `Clear()`를 추가합니다 |
| `ModMemoryScope`: `CreateList`, `CreateHashSet`, `CreateDictionary` | 보관 데이터를 위한 관찰 가능한 컬렉션을 등록합니다 |
| `ModMemoryScope`: `CreateCache` | 적중과 실패를 집계하는 딕셔너리 캐시를 등록합니다. 무효화 및 비우기 시점은 소유자가 정합니다 |
| `BoundedCache<TKey, TValue>` | 항목 수를 제한하고 가장 오래 사용하지 않은 항목부터 제거합니다. 선택적 콜백을 통해 소유 리소스를 해제할 수 있습니다 |
| `Track`, `Untrack` | `IStorageMetrics`를 구현한 사용자 지정 저장소 또는 어댑터를 등록하거나 제거합니다 |

모드 파이프라인에서 로드한 어셈블리의 범위는 `ModMemoryService.Shared.For(assembly)`로 가져옵니다. 범위가 없을 수 있는 독립 실행형 도구나 테스트에서는 `TryFor(assembly)`를 사용합니다. 크기가 제한된 캐시나 사용자 지정 컬렉션은 `Track`으로 등록해 지표를 공개할 수 있습니다.

## DebugHost로 조회

```json
{"command":"memory.stats","mod":"__core__","offset":0,"limit":20}
```

`mod`를 생략하면 `memory.stats`는 모든 소유자의 저장소를 나열합니다. 소유자별로 결과를 필터링해도 `managed_heap_process`는 관리 힙 전체를 나타냅니다. 저장소의 바이트 수는 저장소에서 제공한 추정치입니다. 등록하지 않은 일반 .NET 컬렉션은 프로세스 합계에만 나타납니다. 네이티브 또는 GPU 사용량은 소유자가 추정해야 하며 힙 합계에는 관리 메모리만 포함됩니다.

```json
{"command":"memory.inspect","mod":"__core__","name":"<name from memory.stats>","limit":10}
```

응답의 `next_offset`을 사용해 페이지를 넘기고 `memory.stats`에서 받은 `generation`을 전달해 특정 로드 세대를 지정합니다. 페이지당 최대 100개 항목을 반환합니다. `entries: null`은 저장소가 미리보기를 제공하지 않음을 뜻합니다. 미리보기는 크기 제한 때문에 잘릴 수 있습니다. 명령은 읽기 전용이며 저장소의 자체 지표와 변환 결과를 사용합니다.
