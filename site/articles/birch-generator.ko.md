# 베이크한 가지로 만든 자작나무

절차적 자작나무는 삼각형 22,000개에서 2,600개로 줄었는데도 더 좋아 보이게 되었습니다. 어떤 변형을 시도했는지, 왜 베이크한 가지를 담은 카드에 머물렀는지, 시드가 나무를 어떻게 바꾸는지, 세부 수준이 어떻게 짜여 있는지, 먼 거리에서 자작나무 숲을 무엇이 지탱하는지 정리합니다.

- 날짜: 2026-12-06
- 주제: 3D / Nature and vegetation
- 태그: vegetation, procedural, lod, impostors, godot
- 프로젝트의 소스: vegetation3d_base (비공개), temperate_plants_pack (비공개), terrain_base (비공개), nature_base (비공개)
- 페이지: https://cthangover.ru/articles/birch-generator
- 다른 언어: [English](https://cthangover.ru/articles/birch-generator.md), [Русский](https://cthangover.ru/articles/birch-generator.ru.md), [Español](https://cthangover.ru/articles/birch-generator.es.md), [中文](https://cthangover.ru/articles/birch-generator.zh.md), [日本語](https://cthangover.ru/articles/birch-generator.ja.md), [Tiếng Việt](https://cthangover.ru/articles/birch-generator.vi.md)

## 과제

게임 속 자작나무는 생성기가 레시피와 시드로 만듭니다: 디스크에 모델은 없고, 텍스트 파일 `.plant`와 숫자 하나가 전부입니다.
첫 버전은 가지를 관으로, 잎을 작은 카드로 그대로 그렸고, 근거리 수준 나무 한 그루에 삼각형 22,440개가 들었습니다.
그런 나무로 만든 자작나무 숲은 비쌌고, 게다가 자작나무처럼 보이지도 않았습니다:
수관은 성기고 잎은 크며 늘어진 잎가닥이 없었습니다.

필요한 것은 삼각형 3,000개 이내이면서 근거리에서 자작나무로 알아볼 수 있고 먼 거리에서도 무너지지 않는 나무, 그리고
다른 시드에서 같은 수종의 다른 나무가 나오는 것이었습니다.

![계곡의 자작나무 세 나이](https://cthangover.ru/articles/birch-generator/ages.jpg "어린 나무, 중간 나무, 성숙한 자작나무가 계곡에 서 있고 카메라에서 15 m 떨어져 있습니다. 정오, 높은 품질 단계.")

## 출발점

기법은 GPU Gems의 공개된 식생 장에서 가져왔습니다. 전체 구조는 그곳에서 짧게 정리되어 있습니다: “The trunk and
primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to
add visual complexity.” [1] 여기서 핵심 결정이 나옵니다: 줄기는 메시로 남기고, 그보다 가는 것은
무엇이든 카드 위의 그림으로 넘깁니다.

SpeedTree 장에서는 세 가지를 가져왔습니다. 잎 가장자리는 MSAA 샘플 커버리지로 앨리어싱을 없앱니다: “Alpha to coverage
works well for antialiasing what would otherwise be 1-bit transparency cutouts.” [2] 잎은 뒤에서 비칠 때
따로 조명을 받습니다: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the
major contribution to the illumination is from transmitted light.” [2] 그리고 세부 수준은 뚝 끊기지 않고
서로 녹아들며 바뀝니다.

바람은 Crysis 장의 구조를 따릅니다: “we divide animation into two parts: (1) the main bending, which
animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
[3]. 우리는 전체 굽힘을 루트에 고정하고, 잎의 미세한 움직임은 거리에 따라 줄어들게 했습니다.

![바람에 흔들리는 수관](https://cthangover.ru/articles/birch-generator/wind.webp "바람에 흔들리는 중간 자작나무의 수관, 0–2 척도에서 세기 1. 줄기가 통째로 휘고, 가지와 잎은 그 굽힘 위에서 움직입니다.")

## 시도한 것들

각 행은 게임에서 조립해 촬영한 별도의 레시피입니다. 삼각형 수는 근거리 수준 기준입니다.

| 변형 | 삼각형 | 결과 |
| --- | ---: | --- |
| 원래 자작나무 | 22,440 | 상부 수관이 프레임의 32–34%를 채우고 잎이 큼 |
| 가지 끝에서 휘어지는 카드 | 3,821 | 첫 버전은 성기고 규칙적이었음. 길이와 기울기를 흩뜨리자 나아짐 |
| 카드의 가로 굽힘 | 카드당 8 | 같은 배치에서 상부 수관의 보이는 면적 +6–9% |
| 빽빽하고 좁은 형태 | — | 두 시점에서 채움률 52%와 51%, 겉모습으로 선택 |
| 허용 오차를 둔 직접 작성 가지 구조 | 2,554 | 시드가 정해진 범위 안에서 가지를 움직이고 수종의 실루엣은 유지됨 |
| 사진 기반 잎 텍스처 | 같은 메시 | 실루엣 면적 +8.5–9.2%, 그러나 잎은 큰 채로 남음 |
| 각 카드까지 관으로 만든 잔가지 | 3,922 → 5,956 | 카드가 공중에 떠 보이지 않게 되었지만 그 대가로 삼각형 2,000개가 늘어남 |
| 아틀라스 수동 마킹 | — | 포기: 셀마다 수작업으로 점과 굽힘 선을 찍어야 했음 |
| 베이크한 가지 | 2,604 | 채택 |

```mermaid
xychart-beta
    title "근거리 수준의 삼각형 수"
    x-axis ["원래", "휘어지는 카드", "가지 구조", "관 잔가지", "베이크한 가지"]
    y-axis "삼각형" 0 --> 24000
    bar [22440, 3821, 2554, 5956, 2604]
```

![같은 카메라로 찍은 자작나무 세 버전](https://cthangover.ru/articles/birch-generator/versions.jpg "같은 카메라, 같은 축척, 같은 조명, 시드 1207. 왼쪽부터: 원래 자작나무(삼각형 22,440개), 관 잔가지가 있는 가지 구조(5,956), 베이크한 가지(2,604).")

이 시리즈에서 나온 두 가지 결론이 이후 방향을 정했습니다.

첫째, 카드 위의 그림이 기하학보다 중요합니다. 같은 메시에서도 아틀라스를 바꾸면 수관이
어떤 배치 수정보다 크게 달라졌습니다. 우리는 그림 가장자리의 파편화 정도를 재기 시작했습니다: 셀의 긴 변이
256 px일 때 보이는 픽셀 하나당 “보이는 픽셀 → 투명” 전이의 수입니다. 곧은 새순이 있는 절차적
아틀라스는 0.51–0.58이었고, 사진 아틀라스는 0.68–0.78이었습니다.

둘째, 관으로 만든 잔가지는 막다른 길입니다. 카드 324개 가운데 246개에서 밑동이 목질부에서 7.5 cm 넘게
떨어져 있었고, 카드는 공중에 뜬 것처럼 보였습니다. 잔가지를 덧그려 틈은 없앴지만 나무는 삼각형 3,922개에서
5,956개로 늘었고, 수관은 곧은 새순의 집합으로 남았습니다.

## 카드: 처짐과 굽힘

카드 자체의 형태는 별개의 이야기입니다. 새순 그림을 붙인 평면 카드는 합판 한 장처럼 보입니다: 정면에서는 가지를
보여 주고, 끝단에서는 사라지며, 새순은 줄기에서 곧은 광선처럼 튀어나옵니다. 우리는 세 단계를 거쳤습니다.

**평면 띠.** 끝으로 갈수록 좁아지는 띠입니다. 길이 방향으로 세 구간, 삼각형 여섯 개이고 모두 한
평면에 있습니다.

**처짐.** 같은 여섯 개의 삼각형이지만 중심선이 끝으로 갈수록 포물선을 따라 내려갑니다: 밑동에서 멀수록
더 많이 내려갑니다. 새순이 자기 무게로 늘어지기 시작합니다.

**세로 능선.** 카드는 줄기 선을 따라 길이 방향으로도 나뉩니다. 가운데는 자기 궤적에 남고, 두 날개는 아래로
젖혀집니다. 메시는 3 × 3 정점에 삼각형 여덟 개입니다.

`mods_private/vegetation3d_base/src/Cosmo/CosmoFoldedFoliage.cs` (비공개)
```csharp
var fraction = (float)row / segments;
var center = origin + reach * fraction + Vector3.Down * (sag * fraction * fraction);
var width = halfWidth * (1 - .3f * fraction * fraction);
var tangent = reach + Vector3.Down * (2 * sag * fraction);
var foldDepth = width.Length() * foldSlope * (.87f + .13f * Mathf.Sin(Mathf.Pi * fraction));
for (var column = 0; column <= widthSegments; column++)
{
    var u = (float)column / widthSegments;
    var side = 2 * u - 1;
    // Keep the centre of the stem on its original trajectory. Only the wings fold around it.
    vertices.Add(center + width * side - foldAxis * (foldDepth * Mathf.Abs(side)));
```

![카드 세 단계, 옆에서 본 모습](https://cthangover.ru/articles/birch-generator/strip-side.jpg "같은 카드를 옆에서 본 모습: 평면, 처짐, 처짐과 세로 능선. 부착점과 방향, 크기, 그림은 모두 같습니다.")

![같은 카드를 끝단에서 본 모습](https://cthangover.ru/articles/birch-generator/strip-end.jpg "같은 카드를 새순 끝 쪽 끝단에서 본 모습. 평면 카드는 띠로 눌리고, 처진 카드는 기울기 덕분에 열리며, 능선이 있는 카드는 날개가 쐐기 모양으로 벌어집니다.")

![세 단계의 턴테이블](https://cthangover.ru/articles/birch-generator/strip-turn.webp "카드 한 장의 세 단계를 10° 간격으로 도는 턴테이블. 평면 카드는 한 바퀴에 두 번 선으로 접히고, 능선이 있는 카드는 어느 각도에서나 보입니다.")

| 단계 | 삼각형 | 능선에 의한 굽힘 | 평면보다 낮아진 끝 |
| --- | ---: | ---: | ---: |
| 평면 띠 | 6 | 0° | 0 |
| 처짐 | 6 | 0° | 1.24 m |
| 처짐과 능선 | 8 | 53° | 1.24 m |

예시한 카드의 길이는 2.5 m입니다. 나무의 카드 324개 전체에서 끝은 0.23–1.57 m 내려가고(중앙값 0.67 m), 굽힘은
33–74°입니다(중앙값 50°). 레시피에 지정된 56°에 편차를 주는 것은 시드입니다: 각도가 모두 같으면
무늬처럼 읽혔을 것입니다.

![카드 세 단계에 따른 나무, 아래에서 본 모습](https://cthangover.ru/articles/birch-generator/strip-tree.jpg "카드 세 단계에서의 나무 전체를 수관 아래에서 본 모습. 평면 카드(삼각형 5,308개)에서는 새순이 광선처럼 튀어나오고, 처짐(같은 5,308개)은 수관을 늘어진 잎가닥으로 모으며, 능선(5,956개)은 그 위에 부피를 더합니다.")

주된 일은 처짐이 맡습니다: 수관이 곧바로 무겁고 자작나무처럼 보이게 됩니다. 능선이 더하는 몫은 적지만,
최악의 경우인 카드와 나란한 시선을 가려 줍니다.

## 베이크한 가지

해법은 카드에 새순이 아니라 가지 전체를 그리는 것입니다: 줄기의 호, 갈라짐, 늘어진 잎가닥, 작은 잎 다발입니다.
이런 가지는 나무를 만드는 바로 그 생성기가 개별 잎과 가는 잔가지까지 넣어 훨씬 세밀하게 만듭니다.
그다음 가지를 옆에서 찍어 아틀라스 셀에 넣습니다.

![베이크한 가지 하나](https://cthangover.ru/articles/birch-generator/bough.jpg "셀에 베이크하기 전의 늘어진 가지, 460 px/m. 기하학은 게임에 들어가지 않고 그 스냅숏이 들어갑니다.")

```mermaid
flowchart TD
    R[레시피 .plant와 시드] --> S[골격: 줄기와 가지 지지점]
    L[잎 하나의 이미지] --> B
    S --> B[상세 가지: 줄기, 잔가지, 잎]
    B --> BK[옆에서 셀로 베이크]
    BK --> A[(아틀라스 4096: 색과 투명도)]
    BK --> D[(디테일 아틀라스: 노멀, 러프니스, 투과)]
    BK --> C[디스크립터: 카드 윤곽, 줄기 선, 굽힘]
    S --> K[수관 조립: 지지점 위의 카드]
    A --> K
    C --> K
    K --> F[수종 경계에 맞춘 층 맞춤]
    F --> M[LOD0, LOD1, LOD2 메시]
    M --> I[원거리 시점 아틀라스]
```

베이킹은 수동 마킹이 주지 못하던 것을 제공합니다. 부착점과 줄기 선, 굽힘 선을 가지 골격에서 알 수 있으므로
카드는 실루엣에 자동으로 맞춰지고, 줄기 그림이 나무 위의 지지점을 이어 줍니다.
색과 함께 노멀과 투과 맵이 기록됩니다. Crysis 장에서는 투과 맵을 아티스트가 그립니다: “We
approximate this term by using an artist-made subsurface texture map” [3]; 우리는
색과 같은 기하학에서 이 맵을 얻고, 잎 셰이더에서 이것으로 후면광을 제어합니다:

`mods_private/vegetation3d_base/shaders/plant_leaves.gdshader` (비공개)
```glsl
ROUGHNESS = card.b;
// ...
if (plant_bough_transmission_gain >= 0.0) {
    BACKLIGHT = vec3(clamp(card.a * plant_bough_transmission_gain, 0.0, 1.0))
        * (1.0 - nature_withering * 0.7);
}
```

![빛을 받는 수관과 역광의 수관](https://cthangover.ru/articles/birch-generator/backlight.jpg "같은 나무, 같은 카메라: 왼쪽은 빛이 카메라 쪽에서 오고, 오른쪽은 같은 빛이 나무 뒤에 있습니다. 역광에서도 수관은 검게 죽지 않고 투과로 빛납니다. 중립적인 장면에서 그 차이는 크지 않습니다.")

아틀라스에는 가지 변형이 아홉 가지 있습니다: 늘어진 가지, 빽빽한 캐스케이드와 성긴 캐스케이드, 평평한 부채, 긴 호와
짧은 호, 위로 솟는 끝가지, 잎이 없는 가지입니다. 높이 12.3 m인 중간 자작나무는 이 변형들을 44개 지지점에 얹고 있습니다.
이 나무에서 보이는 목질부는 줄기뿐입니다: 링 26개, 땅 근처 12면과 위쪽 6면, 삼각형 468개.

![중간 자작나무의 수관 근접](https://cthangover.ru/articles/birch-generator/canopy.jpg "중간 자작나무의 수관, 시드 1207, 근거리 수준: 나무 전체에 삼각형 2,604개.")

![중간 자작나무 턴테이블](https://cthangover.ru/articles/birch-generator/turntable.webp "360°를 7.5° 간격으로 도는 턴테이블, 근거리 수준. 평면적인 시점은 없습니다: 카드는 서로 다른 각도로 서 있고 줄기를 따라 구부러져 있습니다.")

### 베이크한 카드의 꺾임

베이크한 카드는 새순이 아니라 길이 두 미터 남짓의 가지 전체를 담고 있어서, 처짐도 다른 방식으로 주어졌습니다.
평면 사각형은 여기서도 정확히 한쪽에서만 좋습니다.
그래서 베이크한 가지의 카드는 줄기 중간의 정점을 중심으로 한 삼각형 여섯 개짜리 부채입니다.
밑동과 끝은 줄기 선 위에 있고, 네 모서리는 뒤로 물러나며, 가운데는 앞으로 나옵니다:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughCard.cs` (비공개)
```csharp
_ => new[] { new Vector3(min.X, origin.Y, 0), new Vector3(left, max.Y, -.10f),
             new Vector3(right, max.Y, -.11f), new Vector3(max.X, tip.Y, 0),
             new Vector3(right, min.Y, -.11f), new Vector3(left, min.Y, -.10f),
             new Vector3(ridge.X, ridge.Y, .12f) }
```

![정면에서 본 카드: 평면, 꺾임, 메시 없음](https://cthangover.ru/articles/birch-generator/card-face.jpg "같은 가지(길이 2.08 m)를 정면에서 본 모습: 삼각형 두 개짜리 평면 사각형, 삼각형 여섯 개짜리 LOD0 카드, 그리고 메시 표시를 끈 같은 카드. 카드 윤곽은 그림 실루엣에 맞춰 잘렸습니다.")

![같은 카드를 끝단에서 본 모습](https://cthangover.ru/articles/birch-generator/card-end.jpg "같은 가지를 거의 끝단에서(평면에서 6°) 본 모습. 평면 카드는 띠로 압축되지만, 꺾임이 있는 카드는 너비를 유지합니다: 두 반쪽이 서로 다른 방향을 봅니다.")

![평면 카드와 꺾임 카드의 턴테이블](https://cthangover.ru/articles/birch-generator/card-turn.webp "같은 가지의 두 변형을 10° 간격으로 도는 턴테이블: 왼쪽이 평면, 오른쪽이 꺾임. 평면이 선으로 접히는 순간에도 꺾임 카드는 보입니다.")

카드 하나와 나무 전체에 대한 측정입니다(시드 1207, LOD0):

| 항목 | 값 |
| --- | ---: |
| 예시한 카드의 줄기 방향 꺾임 | 27° |
| 가운데가 평면에서 나온 거리 | 14.7 cm |
| 평면 카드 대비 끝의 변위 | 6.5 cm, 그중 2.7 cm가 아래로 |
| 능선이 있는 카드 전체(409개 가운데 311개)의 꺾임 | 24–62°, 중앙값 35° |

카드의 끝은 거의 내려가지 않는데, 이것은 오류가 아닙니다. 베이크한 카드에서는 가지가 자기 무게로
늘어지는 모습이 이미 그려져 있습니다: 베이킹 전에 상세 가지 생성기가 그것을 만들고, 아틀라스 셀에는
이미 처진 호가 들어갑니다. 기하학은 줄기에 수직인 방향의 부피만 더합니다.
나무 전체에서 평면 카드와 꺾임 카드의 차이는 가지 하나에서보다 작게 보입니다. 카드가 409개이고
서로 다른 각도로 서 있기 때문입니다. 가장 크게 드러나는 것은 아래에서 가지를 따라 수관을 올려다볼 때입니다.

![아래에서 본 수관: 평면 카드와 꺾임 카드](https://cthangover.ru/articles/birch-generator/tree-fold.jpg "수관을 아래에서 본 모습: 왼쪽은 409개 카드를 모두 평면 사각형으로 바꾼 것이고, 오른쪽은 기본 나무입니다.")

### 우리를 속인 지표

첫 베이크 버전은 모든 수치 기준을 통과했지만 모양 때문에 반려되었습니다. 수관은 개별 점들이 만드는
균일한 잔물결처럼 읽혔습니다: 가지 구조가 없었습니다. 원인은 가장자리 파편화 지표였습니다.
이 지표는 그림이 작은 점으로 흩어질수록 커지는데, 매개변수 탐색은 이 값을 충실히 최대화했습니다.

파편화에 더해 셀 채움률, 잎 다발의 크기, 보이는 목질부의 비율, 줄기 밑동의 두께를 함께 봤습니다. 셀을 다시 만든 뒤
여덟 가지 잎 변형의 파편화는 0.81–0.86으로 남았고, 수관에는 어두운 가지 호가 생겼습니다.
같은 시기에 조명 이음매도 발견했습니다: 수관이 줄기를 따라 어두운 반쪽과 밝은 반쪽으로 나뉘었습니다.
수정 후 두 시점에서 반쪽의 밝기 차이는 4.9%와 1.9%였습니다.

## 시드가 바꾸는 것

시드는 가지 변형과 그 회전과 길이, 지지점 위의 위치, 그리고 줄기의 휘어짐을 고릅니다. 같은 시드는 반드시
같은 메시를 내야 합니다: 서로 독립적인 두 임포트에서 시드 1207의 정점과 인덱스 SHA-256이 일치하고,
시드 3079의 해시는 다릅니다.

![서로 다른 시드의 자작나무 여섯 그루](https://cthangover.ru/articles/birch-generator/seeds.jpg "중간 자작나무의 무작위 시드 여섯 개, 같은 시점. 수관 윤곽과 잎가닥의 배치는 다르고 수종은 같습니다.")

![연속한 시드 열여섯 개](https://cthangover.ru/articles/birch-generator/seeds.webp "한 레시피의 시드 열여섯 개, 카메라는 고정입니다. 줄기의 휘어짐과 수관 윤곽, 아래쪽 가지가 달라지고, 높이와 너비와 빽빽함은 수종의 범위 안에 남습니다.")

시드의 자유는 문제가 되었습니다. 우리는 수종에 프로파일을 지정했습니다: 높이의 열 개 층 각각에서 세 시점
평균으로 허용되는 수관 너비입니다. 레시피를 조정할 때 쓴 두 시드는 프로파일에 들어맞았습니다.
다른 스무 개 가운데서는 여덟 개가 들어맞았습니다. 벗어난 경우는 두 곳에 모였습니다: 완전한 수관이
시작되는 높이 30–40%의 층, 그리고 나무 꼭대기입니다.

모든 층을 수정하면 나무가 서로 같아질 것입니다. 그래서 생성기는 이제 이 두 층만 제한합니다. 생성기는 이미 배치된
카드에서 잎이 차지한 점들을 모으고, 세 방향의 폭을 재고, 폭이 레시피의 경계를 벗어난 경우에만
그 층의 가지를 스케일합니다:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughTierFit.cs` (비공개)
```csharp
internal void Fit()
{
    var upperBase = height * .9f;
    heightScale = Math.Min(1, (height + bounds.LeaderRise - upperBase) / Math.Max(.001f, tip - upperBase));
    lowerScale = TierScale(height * .3f, height * .4f, bounds.LowerWidthMin, bounds.LowerWidthMax);
    upperScale = TierScale(upperBase, height, bounds.UpperWidthMin, bounds.UpperWidthMax);
}
```

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (비공개)
```json
"TierBounds": {
  "LowerWidthMin": 3.395,
  "LowerWidthMax": 3.66,
  "UpperWidthMin": 2.51,
  "UpperWidthMax": 3.12,
  "LeaderRise": 0.35
}
```

| 검사 | 제한 전 | 제한 후 |
| --- | ---: | ---: |
| 대조군 시드 20개 가운데 프로파일에 든 시드 | 8 | 19 |
| 채택된 시드 1207에서 층 너비의 최대 변화 | — | 2.13% |

![층 제한이 없는 경우와 있는 경우의 시드 두 개](https://cthangover.ru/articles/birch-generator/tierfit.jpg "시드 1967472521과 1408719565: 각 쌍에서 왼쪽은 층 제한이 없고 오른쪽은 있습니다. 카드 수와 높이는 같고 배치가 달라집니다. 보정은 의도적으로 작습니다: 눈으로 보면 나무가 거의 같고, 차이는 층 너비 측정이 잡아냅니다.")

남은 벗어남은 시드 1967472521입니다: 60–70% 층의 너비가 허용치를 넘습니다(+18.78%, 허용치는 ±15%).
이 층은 생성기가 제한하지 않으며, 우리는 이 상태로 두었습니다.

## 세부 수준

나무에는 메시 세 개와 원거리 아틀라스가 있습니다. 수준은 완성된 메시를 단순화해서 얻는 것이 아니라 레시피에 정의되어 있습니다.

| 수준 | 삼각형 | 줄기 | 카드 |
| --- | ---: | --- | --- |
| LOD0 | 2,604 | 삼각형 468개: 링 26개, 12면과 6면 | 409개, 카드당 평균 삼각형 5.2개 |
| LOD1 | 1,114 | 삼각형 138개: 링 11개, 8면과 5면 | 409개, 카드당 평균 삼각형 2.4개 |
| LOD2 | 479 | 삼각형 44개: 링 7개, 4면과 3면 | 304개, 카드당 평균 삼각형 1.4개 |
| 원거리 아틀라스 | 사각형 | — | 여러 방향에서 찍은 모델 스냅숏 |

레시피에서 수준은 남기는 카드의 비율, 줄기의 면 수, 삼각형 상한으로 지정합니다:

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (비공개)
```json
"BaseSides": 8,
"UpperSides": 5,
"Keep": 1,
"TriangleLimit": 1300
...
"BaseSides": 4,
"UpperSides": 3,
"Keep": 0.7,
"TriangleLimit": 500
```

여기서 중요한 것은 중간 수준입니다. 이 수준에서는 카드가 하나도 제거되지 않습니다: 단순해지는 것은
카드 자체의 형태와 줄기입니다. 수관의 실루엣과 부피는 그대로이므로 LOD0 → LOD1 전환은 거의 보이지 않습니다.
이것은 거리에 따라 카드 수를 줄이라는 통상적인 조언과 다릅니다: “As a tree recedes into the distance,
larger but fewer leaf clump billboards can be used.” [1] 우리는 세 번째 수준에서만 카드를 줄이며, 409개 가운데 304개가 남습니다.

![세 가지 세부 수준](https://cthangover.ru/articles/birch-generator/lods.jpg "같은 시점에서 본 중간 자작나무의 LOD0, LOD1, LOD2: 삼각형 2,604개, 1,114개, 479개.")

![세 수준의 와이어프레임](https://cthangover.ru/articles/birch-generator/wire.jpg "LOD0, LOD1, LOD2의 와이어프레임. 처음 두 수준에서는 카드 수가 같고 카드 내부 메시가 성겨집니다. 세 번째에서는 카드가 커지고 수가 줄어듭니다.")

![두 수준에서 본 카드 네 장](https://cthangover.ru/articles/birch-generator/cards.jpg "수관 카드 네 장: 그림, 그림 위의 LOD0 메시, 그리고 LOD1 메시. LOD0에서 카드는 가지 실루엣을 따라 잘리고 구부러져 있으며, LOD1에서는 같은 그림을 가진 거의 평평한 사각형입니다.")

높은 품질 단계에서 새 맵의 전환 지점은 다음과 같습니다(2026년 12월 8일 게임 내 측정, 카메라에서
나무 밑동까지의 거리):

| 전환 | 중간값 | 혼합 구간 |
| --- | ---: | ---: |
| LOD0 → LOD1 | 26.9 m | 23.3–30.5 m |
| LOD1 → LOD2 | 50.2 m | 46.6–53.8 m |
| LOD2 → 원거리 아틀라스 | 72.8 m | 58.2–87.3 m |

혼합 구간에서는 두 수준이 모두 그려집니다. SpeedTree에서는 이렇게 합니다: “To cross-fade between LODs, two LOD
models are drawn simultaneously with differing alpha-test reference values.” [2] 같은 곳에서
비용도 밝힙니다: 전환 중간에서 나무가 필요한 것보다 투명해집니다. 우리는 이웃한 수준이 같은 노이즈로
픽셀을 나누고, 각 픽셀은 정확히 그중 한 수준에만 들어갑니다:

`mods_private/vegetation3d_base/shaders/plant_wind.gdshaderinc` (비공개)
```glsl
void plant_lod_fragment(vec2 pixel) {
    if (plant_lod_level < 0.0) return;
    float width = plant_lod_ranges.w;
    float first = smoothstep(plant_lod_ranges.x - width, plant_lod_ranges.x + width, plant_lod_distance);
    float second = smoothstep(plant_lod_ranges.y - width, plant_lod_ranges.y + width, plant_lod_distance);
    float noise = fract(52.9829189 * fract(dot(pixel, vec2(0.06711056, 0.00583715))));
    if (plant_lod_level < 0.5 ? noise < first
        : plant_lod_level < 1.5 ? (noise >= first || noise < second)
        : noise >= second) discard;
    // ...
}
```

근거리 수준은 노이즈가 임계값보다 작을 때 픽셀을 버리고, 다음 수준은 반대의 경우에 버립니다.
전환 구간의 총 커버리지는 온전히 유지되고, 정렬도 필요하지 않습니다.

![여섯 거리에서 본 자작나무 한 그루](https://cthangover.ru/articles/birch-generator/fade.jpg "맵 위의 자작나무 한 그루를 21, 27, 47, 60, 73, 86 m에서 본 모습입니다. 나무가 프레임에서 같은 크기를 차지하도록 화각을 좁혔습니다. 27 m와 47 m는 메시 혼합 구간 안이고, 60–86 m는 원거리 아틀라스로의 전환입니다. 보통 화각에서는 이 거리의 나무가 몇 배나 작습니다.")

## 먼 거리

73 m보다 멀어지면 나무는 같은 모델을 게임 안에서 바로 촬영한 시점 아틀라스를 입힌 사각형이 됩니다
(`mods_private/terrain_base/src/Scatter/TerrainImpostor.cs`). 여기서는 나무 제작 도구에서 보이지 않던 결함 두 가지가 드러났습니다.

**빈 아틀라스.** 계곡을 새 자작나무로 바꾼 뒤 먼 수관이 사라졌습니다: 나무에서 줄기만 남았습니다.
시점 아틀라스에서 잎은 면적의 0.53–0.68%를 차지했습니다. 비교를 위해 같은 실행에서 참나무는 19.3%였습니다.
아틀라스용 스냅숏이 얇게 베이크된 잎을 놓치고 있었습니다. 촬영을 고친 뒤 어린 나무, 중간 나무, 성숙한
나무의 커버리지는 8.05%, 9.47%, 9.77%가 되었고, 수관은 85 m보다 먼 거리에서도 보입니다.

**가장자리의 반점.** 15 m에서 잎 가장자리가 개별 픽셀로 반짝였습니다: 그림이 잘고, 멀어지면
투명도 샘플이 잎에 걸렸다가 빗나가기를 반복합니다. 투명도 밉 레벨을 이동한 결과 프레임당 단일
픽셀 수가 중간 자작나무에서 132개에서 86개로, 성숙한 나무에서 215개에서 144개로 줄었습니다.

메시와 원거리 아틀라스가 만나는 지점에서 수관 색의 차이는 세 나이 모두 정오와 황혼에서 ΔE 3
미만입니다. 다만 원거리 아틀라스는 메시보다 조금 더 어둡고 잘게 읽힙니다. 전환은 혼합 구간 전체를
지나가며 급격한 튐을 만들지 않습니다.

![65 m에서 본 메시와 원거리 아틀라스](https://cthangover.ru/articles/birch-generator/impostor.jpg "65 m에서 망원 렌즈로 찍은 자작나무 한 그루: 왼쪽은 강제로 LOD2, 오른쪽은 강제로 원거리 아틀라스입니다. 아틀라스가 더 거칠고 어두우며, 얇은 잎가닥은 얼룩으로 뭉칩니다. 게임에서는 58 m부터 나타나기 시작해 87 m에서 메시를 완전히 대체하며, 그때 보통 화각에서 나무는 프레임의 작은 부분을 차지합니다.")

![40 m에서 본 숲](https://cthangover.ru/articles/birch-generator/grove-40m.jpg "언덕 위 숲을 40 m에서 본 모습, 정오: 세 나이의 자작나무 13그루, 계곡의 기본 배치입니다.")

![같은 숲을 80 m에서 본 모습](https://cthangover.ru/articles/birch-generator/grove-80m.jpg "같은 숲을 80 m에서 본 모습. 원거리 아틀라스 전환이 78 m에서 끝나던 이전 맵에서 찍었습니다: 프레임의 나무 여덟 그루가 이미 아틀라스로 그려져 있습니다.")

## 나무껍질

줄기는 나무에서 유일하게 눈에 보이는 메시이고, 가까이에서의 모습은 나무껍질 셰이더의 세 층이 떠받칩니다:
색, 노멀 맵, 그리고 하이라이트가 있는 러프니스 맵입니다. 땅 근처에서는 색이 어두워지고, 갈라지는 곳에서는
이음매에서 늘어나지 않도록 텍스처를 세 축으로 투영합니다.

네 번째 층은 패럴랙스입니다: 요철의 높이가 노멀 맵의 알파 채널에 들어 있고, 셰이더가 시선 방향으로
텍스처 좌표를 옮깁니다. 높은 품질 단계에서는 교차점을 정밀화하는 다섯 스텝의 레이 마치를 쓰고,
적용 거리는 10 m입니다:

`mods_private/nature_base/src/NatureBarkShader.cs` (비공개)
```glsl
vec2 bark_depth_offset(sampler2D surface_map, vec2 uv, vec2 dx, vec2 dy, vec2 ray) {
    float above = 1.0 - textureGrad(surface_map, uv, dx, dy).a;
    if (nature_bark_quality == 1) return uv + ray * above;
    const float stride = 0.2;
    vec2 step_uv = ray * stride;
    for (int step_id = 1; step_id <= 5; step_id++) {
        uv += step_uv;
        float below = 1.0 - textureGrad(surface_map, uv, dx, dy).a - float(step_id) * stride;
        if (below <= 0.0) return uv + step_uv * (below / max(above - below, 0.0001));
        above = below;
    }
    return uv;
}
```

자작나무에서는 이 층이 아무것도 주지 않으며, 기사를 위한 촬영이 그것을 보여 주었습니다.
깊이는 나무껍질 타일 크기로 나눈 값이 셰이더에 들어갑니다:

`mods_private/vegetation3d_base/src/PlantPrepared.cs` (비공개)
```csharp
animatedBark.SetShaderParameter("bark_parallax_depth", source.Recipe.BarkParallaxDepth / source.Recipe.BarkUvMetres);
```

| 레시피 | 깊이 | 나무껍질 타일 | 텍스처 좌표에서의 이동 |
| --- | ---: | ---: | ---: |
| 중간 자작나무 | 2 mm | 10 m | 0.0002 |
| 성숙한 자작나무 | 2 mm | 20.5 m | 0.0001 |
| 참나무 | 8 mm | 1.2 m | 0.0067 |

| 프레임 비교(108만 픽셀) | 차이가 8/255보다 큰 픽셀 |
| --- | ---: |
| 성숙한 자작나무, 패럴랙스 끔과 켬 | 42 |
| 중간 자작나무, 패럴랙스 끔과 켬 | 약 340 |
| 성숙한 자작나무, 노멀 맵 없음과 있음 | 87,550 |
| 참나무, 패럴랙스 끔과 켬 | 약 142,000 |

![패럴랙스 없이와 함께 본 자작나무와 참나무의 껍질](https://cthangover.ru/articles/birch-generator/bark.jpg "왼쪽부터: 패럴랙스 없이와 함께 본 중간 자작나무 줄기, 패럴랙스 없이와 함께 본 참나무 줄기. 자작나무는 프레임이 일치하고, 참나무는 갈라진 틈이 깊이를 얻습니다.")

![노멀 맵 없이와 함께 본 성숙한 자작나무의 밑동](https://cthangover.ru/articles/birch-generator/bark-normal.jpg "1.2 m에서 본 성숙한 자작나무의 밑동: 색만 있는 경우와 색에 노멀 맵을 더한 경우. 요철은 노멀 맵이 만들지만, 이 거리에서는 텍스처 자체가 흐릿합니다: 타일 하나가 줄기 20.5 m에 늘어나 있습니다.")

결론은 단순합니다: 지금 자작나무 껍질의 요철은 전부 노멀 맵에 있고, 자작나무의 패럴랙스는 레시피에서
켜져 있지만 동작하지 않습니다. 그것이 동작하려면 먼저 적어도 밑동에서 촘촘한 껍질이 필요합니다.

## 세 가지 나이

숲 하나에 레시피 하나로는 부족합니다: 높이가 같은 나무들은 반복되는 가지보다 생성기를 더 강하게 드러냅니다.
어린 자작나무와 성숙한 자작나무도 같은 메커니즘으로 만들었습니다. 계곡에서는 25%, 60%, 15%의 비율로 섞여 있습니다.

| 나이 | 높이 | LOD0 / LOD1 / LOD2 삼각형 | 차이 |
| --- | ---: | ---: | --- |
| 어린 나무 | 6.1 m | LOD0 1,458개 | 잎이 1.7 m부터, 중간 나무보다 밝고, 껍질에 어두운 판이 없음 |
| 중간 나무 | 12.3–12.6 m | 2,604 / 1,114 / 479 | 좁은 수관, 어두운 밑동이 짧음 |
| 성숙한 나무 | 17.3–18.4 m | 최대 4,820 / 2,010 / 696 | 골격 가지 일곱 개를 관으로, 수관 약 7 m, 잎가닥 1.0–1.6 m |

성숙한 자작나무는 처음에 중간 나무를 확대해서 얻었지만 통하지 않았습니다: 커다란 기둥이 다발을 얹은
장대처럼 읽혔습니다. 늙은 나무는 구조가 다르므로 골격도 따로입니다: 두꺼운 가지 일곱 개를 메시로 하고,
그 위에 이차 가지 28개가 있고, 그 가지에 이미 카드가 붙어 있습니다. 수관 채움률은 다섯 시드와 여섯
시점에서 39.8–42.9%에서 60.3–67.9%로 늘었습니다.

![같은 축척의 세 나이](https://cthangover.ru/articles/birch-generator/ages-scale.jpg "같은 축척의 어린 나무, 중간 나무, 성숙한 나무: 6.1, 12.6, 18.4 m; 삼각형 1,458개, 2,604개, 4,796개.")

![성숙한 수관의 홈, 이전과 이후](https://cthangover.ru/articles/birch-generator/notch.jpg "성숙한 수관의 한 구간을 10 m에서, 이차 가지를 더하기 전과 후에 찍은 모습: 줄기 옆의 빈 공간이 완전히 닫히지는 않았습니다.")

## 비용

RTX 4070 Ti, Forward+, A–B–B–A 순서로 번갈아 측정했습니다.

| 측정 | 이전 | 베이크한 가지 |
| --- | ---: | ---: |
| 나무 64그루 테스트 스탠드, GPU 시간, 중앙값(이전은 가지 구조 버전) | 1.24–1.35 ms | 0.94 ms |
| 계곡 안뜰 진입(이전은 원래 자작나무) | 17.11 s | 16.62 s |

새 자작나무를 쓴 계곡 경로에서 드로우 콜은 4.1% 줄고, GPU 시간은 16.3% 줄었습니다.

가지 아틀라스는 수종당 4096 × 4096 텍스처 두 장이며, 모든 나이와 시드가 공유합니다.

## 레시피 전체

나무 전체가 파일 하나로 기술됩니다. 아래는 중간 자작나무의 레시피를 줄이지 않고 그대로 옮긴 것입니다:
줄기, 수관 층, 가지 변형, 세부 수준, 나무껍질, 층 경계입니다.

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (비공개) · 354줄 · 7.5 KB · 다운로드: https://cthangover.ru/articles/birch-generator/birch_baked_column.plant
```json
{
  "Format": "cth.plant.v1",
  "Species": "birch_baked_column",
  "GrowthForm": "branching",
  "AuthoringCategory": "tree",
  "Seed": 1207,
  "Height": 12.33,
  "Radius": 0.066,
  "Trunks": 1,
  "TrunkQuality": 2,
  "Lean": 0.027,
  "Wobble": 0.24,
  "Flare": 0.0,
  "Branches": [],
  "BarkVisible": true,
  "LeafDouble": false,
  "LeafTip": false,
  "LeafTint": [
    1.36,
    1.252,
    1.43
  ],
  "LeafSpecular": 0.02,
  "WindResponse": 0.067,
  "TrunkWindResponse": 0.012,
  "MaxTriangles": 3000,
  "BoughAtlas": "boughs/birch_bough_atlas.json",
  "BoughCrown": {
    "PrimarySupports": 44,
    "RollDegrees": 49,
    "EnvelopeScale": 1.095,
    "Trunk": {
      "RingHeightFractions": [
        0,
        0.004,
        0.009,
        0.017,
        0.029,
        0.042,
        0.054,
        0.068,
        0.084,
        0.101,
        0.117,
        0.134,
        0.15,
        0.161,
        0.185,
        0.225,
        0.28,
        0.34,
        0.408,
        0.47,
        0.54,
        0.615,
        0.69,
        0.748,
        0.78,
        0.797
      ],
      "RadiusMetres": [
        0.112,
        0.105,
        0.094,
        0.084,
        0.075,
        0.066,
        0.063,
        0.061,
        0.06,
        0.0585,
        0.057,
        0.0555,
        0.055,
        0.054,
        0.053,
        0.052,
        0.054,
        0.052,
        0.049,
        0.048,
        0.045,
        0.043,
        0.033,
        0.026,
        0.016,
        0.006
      ],
      "BaseSides": 12,
      "UpperSides": 6,
      "DenseBaseHeight": 2,
      "BaseSweepMetres": 0.091
    },
    "Bands": [
      {
        "Cards": 0,
        "RadiusMin": 0.15,
        "RadiusMax": 0.45,
        "PitchMin": -8,
        "PitchMax": 26,
        "ScaleMin": 0.57,
        "ScaleMax": 0.82,
        "VariantWeights": {
          "bare-lateral": 6,
          "short-tip": 3,
          "sparse-cascade": 2
        }
      },
      {
        "Cards": 3,
        "RadiusMin": 0.55,
        "RadiusMax": 1.2,
        "PitchMin": -5,
        "PitchMax": 9,
        "ScaleMin": 0.59,
        "ScaleMax": 0.76,
        "VariantWeights": {
          "short-tip": 4,
          "sparse-cascade": 3,
          "bare-lateral": 3
        },
        "Basal": {
          "Sectors": 2,
          "HeadingDegrees": 9,
          "SpreadDegrees": 3,
          "ReachMin": 0.81,
          "ReachMax": 0.89
        }
      },
      {
        "Cards": 5,
        "RadiusMin": 0.31,
        "RadiusMax": 0.89,
        "PitchMin": -12,
        "PitchMax": 21,
        "ScaleMin": 0.75,
        "ScaleMax": 0.92,
        "VariantWeights": {
          "short-tip": 4,
          "sparse-cascade": 4,
          "bare-lateral": 6
        },
        "Basal": {
          "Sectors": 4,
          "HeadingDegrees": 13,
          "SpreadDegrees": 6,
          "ReachMin": 1.24,
          "ReachMax": 1.37
        }
      },
      {
        "Cards": 5,
        "RadiusMin": 0.45,
        "RadiusMax": 1.1,
        "PitchMin": -14,
        "PitchMax": 18,
        "ScaleMin": 0.53,
        "ScaleMax": 0.74,
        "VariantWeights": {
          "bare-lateral": 6,
          "short-tip": 3,
          "sparse-cascade": 2
        },
        "Basal": {
          "Sectors": 4,
          "HeadingDegrees": 12,
          "SpreadDegrees": 6,
          "ReachMin": 1.44,
          "ReachMax": 1.62
        }
      },
      {
        "Cards": 27,
        "RadiusMin": 0.55,
        "RadiusMax": 1.52,
        "PitchMin": -10,
        "PitchMax": 50,
        "ScaleMin": 0.5883,
        "ScaleMax": 0.917,
        "VariantWeights": {
          "sparse-cascade": 4,
          "pendulous": 6,
          "long-arch": 3,
          "bare-lateral": 3
        }
      },
      {
        "Cards": 62,
        "RadiusMin": 0.68,
        "RadiusMax": 1.8,
        "PitchMin": -10,
        "PitchMax": 51,
        "ScaleMin": 0.6662,
        "ScaleMax": 1.0036,
        "VariantWeights": {
          "pendulous": 6,
          "long-arch": 4,
          "dense-cascade": 10,
          "flat-fan": 3,
          "bare-lateral": 1
        }
      },
      {
        "Cards": 88,
        "RadiusMin": 0.64,
        "RadiusMax": 1.79,
        "PitchMin": -10,
        "PitchMax": 52,
        "ScaleMin": 0.6575,
        "ScaleMax": 1.0122,
        "VariantWeights": {
          "pendulous": 6,
          "dense-cascade": 10,
          "short-arch": 3,
          "flat-fan": 3,
          "bare-lateral": 1
        }
      },
      {
        "Cards": 87,
        "RadiusMin": 0.6,
        "RadiusMax": 1.68,
        "PitchMin": -7,
        "PitchMax": 61,
        "ScaleMin": 0.6315,
        "ScaleMax": 0.9343,
        "VariantWeights": {
          "pendulous": 6,
          "dense-cascade": 10,
          "short-arch": 4,
          "flat-fan": 3,
          "ascending-leader": 3
        }
      },
      {
        "Cards": 78,
        "RadiusMin": 0.46108999999999994,
        "RadiusMax": 1.62,
        "PitchMin": 20,
        "PitchMax": 69,
        "ScaleMin": 0.5292,
        "ScaleMax": 0.8304,
        "VariantWeights": {
          "ascending-leader": 8,
          "short-tip": 5,
          "short-arch": 5,
          "pendulous": 2
        }
      },
      {
        "Cards": 10,
        "RadiusMin": 0.2,
        "RadiusMax": 0.62,
        "PitchMin": 66,
        "PitchMax": 81,
        "ScaleMin": 0.72,
        "ScaleMax": 0.97,
        "VariantWeights": {
          "ascending-leader": 9,
          "short-tip": 4
        }
      }
    ],
    "Cutout": 0.366,
    "Lods": [
      {
        "RingIndices": [
          0,
          2,
          4,
          6,
          9,
          13,
          16,
          19,
          21,
          23,
          25
        ],
        "BaseSides": 8,
        "UpperSides": 5,
        "Keep": 1,
        "TriangleLimit": 1300
      },
      {
        "RingIndices": [
          0,
          4,
          9,
          14,
          19,
          23,
          25
        ],
        "BaseSides": 4,
        "UpperSides": 3,
        "Keep": 0.7,
        "TriangleLimit": 500
      }
    ],
    "TierBounds": {
      "LowerWidthMin": 3.395,
      "LowerWidthMax": 3.66,
      "UpperWidthMin": 2.51,
      "UpperWidthMax": 3.12,
      "LeaderRise": 0.35
    }
  },
  "BarkTexture": "textures/birch_column_forest_bark.png",
  "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png",
  "BarkRoughnessTexture": "textures/birch_column_dry_roughness.png",
  "BarkUvMetres": 10.0,
  "BarkUvFitTaper": false,
  "BarkParallaxDepth": 0.002,
  "BarkTaperDensityMultiplier": 8,
  "TextureSets": [
    {
      "Id": "forest",
      "Variants": [
        {
          "BarkTexture": "textures/birch_column_forest_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        },
        {
          "BarkTexture": "textures/birch_column_field_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        },
        {
          "BarkTexture": "textures/birch_column_swamp_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        }
      ]
    },
    {
      "Id": "field",
      "Variants": [
        {
          "BarkTexture": "textures/birch_column_field_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        }
      ]
    },
    {
      "Id": "swamp",
      "Variants": [
        {
          "BarkTexture": "textures/birch_column_swamp_bark.png",
          "BarkNormalTexture": "textures/birch_baked_trunk_normal_height.png"
        }
      ]
    }
  ],
  "BarkSpecular": 0.085
}
```

## 남은 것

- 스무 개 중 한 시드는 생성기가 제한하지 않는 층에서 프로파일을 벗어납니다.
- 원거리 아틀라스는 메시보다 어둡고 잘게 보입니다. 전환은 매끄럽지만 차이는 있습니다.
- 계곡의 수관은 10 m 거리에서 채움률이 나무 제작 도구의 값과 최대 4퍼센트포인트까지 어긋납니다.
- 성숙한 수관의 홈에서는 하늘이 줄었지만(대조 구간에서 91% → 48%) 홈 자체는 보입니다.
- 자작나무 껍질의 패럴랙스는 보이지 않고, 성숙한 자작나무의 밑동은 가까이서 흐릿합니다: 텍스처가 줄기 10–20 m에 늘어나 있습니다.
- 소나무와 가문비나무는 같은 방식으로 아직 자작나무에 미치지 못합니다: 삼각형 6천 개로는 가까이서 디테일이 부족합니다.
  메커니즘은 공통이고, 침엽수용 가지 그림은 다른 것이 필요합니다.

## 참고 문헌

1. David Whatley. [GPU Gems 2, Chapter 1. Toward Photorealism in Virtual Botany](https://developer.nvidia.com/gpugems/gpugems2/part-i-geometric-complexity/chapter-1-toward-photorealism-virtual-botany). NVIDIA Developer. 접속일 2026-12-08.
   - 인용: “The trunk and primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to add visual complexity.”
   - 인용: “As a tree recedes into the distance, larger but fewer leaf clump billboards can be used.”
2. Alexander Kharlamov, Iain Cantlay, Yury Stepanenko. [GPU Gems 3, Chapter 4. Next-Generation SpeedTree Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-4-next-generation-speedtree-rendering). NVIDIA Developer. 접속일 2026-12-08.
   - 인용: “Alpha to coverage works well for antialiasing what would otherwise be 1-bit transparency cutouts.”
   - 인용: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the major contribution to the illumination is from transmitted light.”
   - 인용: “To cross-fade between LODs, two LOD models are drawn simultaneously with differing alpha-test reference values.”
   - 결론을 뒷받침함: “at some points during a transition, the overall tree is still more transparent than we would like”
3. Tiago Sousa. [GPU Gems 3, Chapter 16. Vegetation Procedural Animation and Shading in Crysis](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis). NVIDIA Developer. 접속일 2026-12-08.
   - 인용: “we divide animation into two parts: (1) the main bending, which animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
   - 인용: “We approximate this term by using an artist-made subsurface texture map”
