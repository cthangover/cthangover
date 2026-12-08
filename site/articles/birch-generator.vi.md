# Bạch dương từ những cành bake

Cây bạch dương procedural đi từ 22 nghìn tam giác xuống 2,6 nghìn mà trông lại tốt hơn. Chúng tôi kể lại những phương án đã thử, vì sao dừng ở card với cành bake, seed thay đổi cây như thế nào, các mức chi tiết được tổ chức ra sao và nhờ đâu lùm cây vẫn đứng được ở cảnh xa.

- Ngày: 2026-12-06
- Chủ đề: 3D / Nature and vegetation
- Thẻ: vegetation, procedural, lod, impostors, godot
- Mã nguồn trong dự án: vegetation3d_base (riêng tư), temperate_plants_pack (riêng tư), terrain_base (riêng tư), nature_base (riêng tư)
- Trang: https://cthangover.ru/articles/birch-generator
- Ngôn ngữ khác: [English](https://cthangover.ru/articles/birch-generator.md), [Русский](https://cthangover.ru/articles/birch-generator.ru.md), [Español](https://cthangover.ru/articles/birch-generator.es.md), [中文](https://cthangover.ru/articles/birch-generator.zh.md), [日本語](https://cthangover.ru/articles/birch-generator.ja.md), [한국어](https://cthangover.ru/articles/birch-generator.ko.md)

## Bài toán

Cây bạch dương trong game do bộ sinh dựng theo công thức và seed: trên đĩa không có model, chỉ có một file văn bản `.plant` và một con số.
Phiên bản đầu dựng cành thành ống đúng như hình học thật, tán lá bằng những card nhỏ, và tốn 22.440 tam giác cho mỗi cây
ở mức gần. Một lùm cây như vậy vừa đắt, vừa không ra dáng bạch dương: tán thưa, lá
to, không có những lọn buông xuống.

Cần một cây trong giới hạn 3.000 tam giác, nhận ra được là bạch dương khi ở gần và không bị vỡ khi ở xa, và
seed khác phải cho ra một cây khác nhưng vẫn cùng loài.

![Ba lứa tuổi bạch dương trong thung lũng](https://cthangover.ru/articles/birch-generator/ages.jpg "Bạch dương non, trung bình và già trong thung lũng, cách camera 15 m. Giữa trưa, mức chất lượng cao.")

## Xuất phát từ đâu

Các kỹ thuật ở đây lấy từ những chương công khai của GPU Gems về thảm thực vật. Cách làm chung ở đó được tóm gọn: “The trunk and
primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to
add visual complexity.” [1] Từ đó ra đời quyết định chính: thân cây vẫn là mesh, còn mọi thứ mảnh hơn
đều đi vào hình vẽ trên card.

Từ chương về SpeedTree chúng tôi lấy ba thứ. Mép tán lá được làm mượt nhờ độ phủ của các mẫu MSAA: “Alpha to coverage
works well for antialiasing what would otherwise be 1-bit transparency cutouts.” [2] Lá khi bị chiếu từ phía sau
được tính sáng riêng: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the
major contribution to the illumination is from transmitted light.” [2] Và các mức chi tiết
không chuyển bằng một cú bật, mà bằng cách hoà tan mức này vào mức kia.

Gió được làm theo sơ đồ từ chương về Crysis: “we divide animation into two parts: (1) the main bending, which
animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
[3]. Ở chúng tôi, độ uốn chung được neo ở gốc, còn chuyển động nhỏ của tán lá tắt dần theo khoảng cách.

![Tán cây trong gió](https://cthangover.ru/articles/birch-generator/wind.webp "Tán bạch dương trung bình trong gió, lực 1 theo thang 0–2. Thân cây uốn toàn bộ, cành và lá chuyển động trên nền độ uốn đó.")

## Những gì đã thử

Mỗi dòng là một công thức riêng, được dựng và chụp trong game. Số tam giác tính cho mức gần.

| Phương án | Tam giác | Kết quả |
| --- | ---: | --- |
| Bạch dương ban đầu | 22.440 | tán trên lấp 32–34% khung hình, lá to |
| Card uốn được ở đầu cành | 3.821 | phiên bản đầu thưa và quá đều; sự phân tán độ dài và độ nghiêng đã cải thiện được điều đó |
| Card gấp ngang | 8 tam giác mỗi card | diện tích nhìn thấy của tán trên +6–9% với cùng cách bố trí |
| Dạng hẹp và dày | — | độ lấp đầy 52% và 51% ở hai góc nhìn, chọn theo ngoại hình |
| Sơ đồ nhánh do nhóm tự dựng, có dung sai | 2.554 | seed dịch chuyển nhánh trong giới hạn cho trước, silhouette của loài được giữ |
| Họa tiết lá kiểu ảnh chụp | cùng mesh | diện tích silhouette +8,5–9,2%, nhưng lá vẫn to |
| Que nhỏ dạng ống tới từng card | 3.922 → 5.956 | card không còn lơ lửng, nhưng phải trả giá bằng 2.000 tam giác |
| Đánh dấu atlas bằng tay | — | đã bỏ: mỗi ô đều phải đặt tay các điểm và đường gấp |
| Cành bake | 2.604 | được chọn |

```mermaid
xychart-beta
    title "Số tam giác ở mức gần"
    x-axis ["ban đầu", "card uốn được", "sơ đồ nhánh", "que nhỏ dạng ống", "cành bake"]
    y-axis "tam giác" 0 --> 24000
    bar [22440, 3821, 2554, 5956, 2604]
```

![Ba phiên bản bạch dương từ cùng một camera](https://cthangover.ru/articles/birch-generator/versions.jpg "Một camera, một tỉ lệ, một ánh sáng, seed 1207. Từ trái sang phải: bạch dương ban đầu (22.440 tam giác), sơ đồ nhánh với que nhỏ dạng ống (5.956), cành bake (2.604).")

Hai kết luận từ loạt thử này quyết định những bước sau.

Thứ nhất: hình vẽ trên card quan trọng hơn hình học. Với cùng một mesh, việc đổi atlas thay đổi tán mạnh hơn
mọi chỉnh sửa cách bố trí. Chúng tôi bắt đầu đo độ vụn của mép hình vẽ: số lần chuyển “pixel nhìn thấy → trong suốt”
trên một pixel nhìn thấy, với cạnh dài của ô là 256 px. Với atlas procedural có chồi thẳng, chỉ số này là 0,51–0,58,
với atlas kiểu ảnh chụp là 0,68–0,78.

Thứ hai: que nhỏ dạng ống là bế tắc. Ở 246 trong 324 card, phần đế cách phần gỗ xa hơn 7,5 cm, và
các card trông như đang treo lơ lửng. Vẽ thêm que nhỏ xoá được khe hở và nâng cây từ 3.922 lên 5.956 tam giác, nhưng
tán vẫn chỉ là một tập hợp những chồi thẳng.

## Card: độ võng và nếp gấp

Hình dạng của bản thân card là một câu chuyện riêng. Card phẳng với hình vẽ một chồi trông như tấm ván ép: nhìn chính diện thì thấy một cành, nhìn từ đầu
thì nó biến mất, còn các chồi chĩa thẳng ra khỏi thân thành từng tia. Chúng tôi đã đi qua ba giai đoạn.

**Dải phẳng.** Một dải hẹp dần về phía cuối, gồm ba đoạn theo chiều dài, sáu tam giác, tất cả trong cùng một
mặt phẳng.

**Độ võng.** Vẫn sáu tam giác đó, nhưng đường trục hạ xuống về phía cuối theo một parabol: càng xa
phần đế thì càng mạnh. Chồi bắt đầu buông xuống dưới trọng lượng của chính nó.

**Gân dọc.** Card còn được chia thêm theo chiều dọc, men theo đường thân cành. Phần giữa vẫn nằm trên quỹ đạo của nó, còn
hai cánh gập xuống. Mesh 3 × 3 đỉnh, tám tam giác.

`mods_private/vegetation3d_base/src/Cosmo/CosmoFoldedFoliage.cs` (riêng tư)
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

![Ba giai đoạn của card nhìn từ bên](https://cthangover.ru/articles/birch-generator/strip-side.jpg "Cùng một card nhìn từ bên: phẳng, có độ võng, có độ võng và gân dọc. Điểm gắn, hướng, kích thước và hình vẽ đều như nhau.")

![Ba giai đoạn của card nhìn từ đầu](https://cthangover.ru/articles/birch-generator/strip-end.jpg "Cùng card đó nhìn từ phía đầu chồi. Card phẳng bị nén thành một dải, card có độ võng mở ra nhờ độ nghiêng, card có gân thì hai cánh xoè ra thành hình nêm.")

![Vòng xoay ba giai đoạn](https://cthangover.ru/articles/birch-generator/strip-turn.webp "Vòng xoay ba giai đoạn của một card, bước 10°. Card phẳng hai lần co lại thành một đường trong mỗi vòng xoay, card có gân thì góc nào cũng nhìn thấy.")

| Giai đoạn | Tam giác | Độ gấp theo gân | Đầu card thấp hơn card phẳng |
| --- | ---: | ---: | ---: |
| Dải phẳng | 6 | 0° | 0 |
| Độ võng | 6 | 0° | 1,24 m |
| Độ võng và gân | 8 | 53° | 1,24 m |

Card trong hình dài 2,5 m. Trên toàn bộ 324 card của cây, đầu card hạ xuống 0,23–1,57 m (trung vị 0,67 m),
độ gấp là 33–74° (trung vị 50°). Với 56° đặt trong công thức, độ phân tán là do seed tạo ra: nếu các góc giống hệt nhau thì sẽ bị hiểu
thành một hoa văn.

![Cả cây ở ba giai đoạn của card, nhìn từ dưới](https://cthangover.ru/articles/birch-generator/strip-tree.jpg "Toàn bộ cây ở ba giai đoạn, nhìn từ dưới lên tán. Với card phẳng (5.308 tam giác), các chồi chĩa ra thành tia; độ võng (vẫn 5.308) gom tán thành những lọn buông xuống; gân (5.956) thêm khối phía trên đó.")

Phần lớn công việc do độ võng đảm nhiệm: tán lập tức trở nên nặng và đúng chất bạch dương. Gân đóng góp ít hơn, nhưng
xử lý được trường hợp xấu nhất — nhìn dọc theo card.

## Cành bake

Giải pháp là vẽ trên card không phải một chồi mà cả một cành: vòng cung của thân cành, các chỗ phân nhánh, những lọn buông xuống, các chùm lá
nhỏ. Cành như vậy do chính bộ sinh của cây tạo ra, chỉ khác là ở mức chi tiết cao hơn: có lá riêng lẻ và
những que nhỏ mảnh. Sau đó nó được chụp từ bên vào một ô của atlas.

![Một cành bake](https://cthangover.ru/articles/birch-generator/bough.jpg "Cành buông xuống trước khi bake vào ô, 460 px mỗi mét. Hình học không đi vào game, chỉ ảnh chụp của nó đi vào.")

```mermaid
flowchart TD
    R[Công thức .plant và seed] --> S[Khung: thân và các điểm tựa của cành]
    L[Ảnh của một lá] --> B
    S --> B[Cành chi tiết: thân cành, que nhỏ, lá]
    B --> BK[Bake từ bên vào một ô]
    BK --> A[(Atlas 4096: màu và độ trong suốt)]
    BK --> D[(Atlas chi tiết: normal, độ nhám, truyền sáng)]
    BK --> C[Bộ mô tả: đường viền card, đường thân cành, nếp gấp]
    S --> K[Lắp tán: card trên các điểm tựa]
    A --> K
    C --> K
    K --> F[Khớp các tầng theo giới hạn của loài]
    F --> M[Mesh LOD0, LOD1, LOD2]
    M --> I[Atlas xa của các góc nhìn]
```

Bake cho ta thứ mà cách đánh dấu thủ công không cho được. Điểm gắn, đường thân cành và đường gấp đều đã biết từ
khung của cành, nên card được khớp vào silhouette một cách tự động và hình vẽ thân cành nối tiếp điểm tựa trên cây.
Cùng với màu, các normal và bản đồ truyền sáng cũng được ghi. Trong chương về Crysis, bản đồ truyền sáng do họa sĩ vẽ: “We
approximate this term by using an artist-made subsurface texture map” [3]; ở chúng tôi nó
được sinh ra từ chính hình học đã tạo ra màu, và trong shader của tán lá nó điều khiển ánh sáng phía sau:

`mods_private/vegetation3d_base/shaders/plant_leaves.gdshader` (riêng tư)
```glsl
ROUGHNESS = card.b;
// ...
if (plant_bough_transmission_gain >= 0.0) {
    BACKLIGHT = vec3(clamp(card.a * plant_bough_transmission_gain, 0.0, 1.0))
        * (1.0 - nature_withering * 0.7);
}
```

![Tán cây thuận sáng và ngược sáng](https://cthangover.ru/articles/birch-generator/backlight.jpg "Một cây và một camera: bên trái ánh sáng từ phía camera, bên phải cũng ánh sáng đó nhưng ở sau cây. Khi ngược sáng, tán không bị đen mà sáng xuyên qua; trong cảnh trung tính mức khác biệt vừa phải.")

Trong atlas có chín biến thể của cành: buông xuống, dạng thác dày và thưa, quạt phẳng, vòng cung dài và ngắn,
ngọn hướng lên và cành trụi. Bạch dương trung bình cao 12,3 m mang chúng trên 44 điểm tựa. Phần gỗ nhìn thấy ở nó
chỉ là thân cây: 26 vòng, 12 mặt ở gốc và 6 ở phía trên, 468 tam giác.

![Tán bạch dương trung bình, cận cảnh](https://cthangover.ru/articles/birch-generator/canopy.jpg "Tán bạch dương trung bình, seed 1207, mức gần: 2.604 tam giác cho toàn bộ cây.")

![Vòng xoay bạch dương trung bình](https://cthangover.ru/articles/birch-generator/turntable.webp "Vòng xoay 360° với bước 7,5°, mức gần. Không có góc nhìn phẳng: các card đặt ở những góc khác nhau và được gấp dọc theo thân cành.")

### Nếp gấp của card bake

Card bake không còn mang một chồi mà mang cả một cành dài khoảng hai mét, và ở đây độ võng được giải quyết
theo cách khác. Hình chữ nhật phẳng ở đây cũng chỉ tốt ở đúng một phía. Vì vậy card của cành bake là một hình quạt gồm sáu
tam giác quanh một đỉnh nằm ở giữa thân cành. Phần đế và phần đầu nằm trên đường thân cành, bốn góc được kéo
về phía sau, phần giữa đẩy ra phía trước:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughCard.cs` (riêng tư)
```csharp
_ => new[] { new Vector3(min.X, origin.Y, 0), new Vector3(left, max.Y, -.10f),
             new Vector3(right, max.Y, -.11f), new Vector3(max.X, tip.Y, 0),
             new Vector3(right, min.Y, -.11f), new Vector3(left, min.Y, -.10f),
             new Vector3(ridge.X, ridge.Y, .12f) }
```

![Card nhìn chính diện: phẳng, có nếp gấp, không có mesh](https://cthangover.ru/articles/birch-generator/card-face.jpg "Cùng một cành dài 2,08 m nhìn chính diện: hình chữ nhật phẳng gồm hai tam giác, card LOD0 gồm sáu tam giác và chính nó khi bỏ mesh. Đường viền của card được cắt theo silhouette của hình vẽ.")

![Cùng card đó nhìn từ đầu](https://cthangover.ru/articles/birch-generator/card-end.jpg "Cùng cành đó nhìn gần như từ phía đầu (6° so với mặt phẳng). Card phẳng bị nén thành một dải, card có nếp gấp giữ được chiều rộng: hai nửa của nó hướng về hai phía khác nhau.")

![Vòng xoay card phẳng và card có nếp gấp](https://cthangover.ru/articles/birch-generator/card-turn.webp "Vòng xoay hai biến thể của cùng một cành, bước 10°: bên trái là phẳng, bên phải là có nếp gấp. Đúng lúc card phẳng co lại thành đường thì card kia vẫn nhìn thấy được.")

Đo trên một card và trên toàn bộ cây (seed 1207, LOD0):

| Đại lượng | Giá trị |
| --- | ---: |
| Nếp gấp dọc thân ở card trong hình | 27° |
| Độ nhô của phần giữa so với mặt phẳng | 14,7 cm |
| Độ dịch của đầu card so với card phẳng | 6,5 cm, trong đó 2,7 cm hướng xuống |
| Nếp gấp trên toàn bộ card có gân (311 trong 409) | 24–62°, trung vị 35° |

Đầu card gần như không hạ xuống, và đó không phải là lỗi. Với card bake, độ buông của cành dưới trọng lượng của chính nó
đã được vẽ sẵn: bộ sinh cành chi tiết tạo ra nó trước khi bake, và vào ô atlas là một vòng cung đã võng sẵn.
Hình học chỉ thêm khối ngang thân cành. Trên cả cây, khác biệt giữa card phẳng và
card có nếp gấp ít nhận ra hơn so với trên một cành, vì có 409 card và chúng đặt ở những góc khác nhau;
rõ nhất là khi nhìn từ dưới lên tán, dọc theo các cành.

![Tán nhìn từ dưới: card phẳng và card có nếp gấp](https://cthangover.ru/articles/birch-generator/tree-fold.jpg "Nhìn từ dưới lên tán: bên trái toàn bộ 409 card được thay bằng hình chữ nhật phẳng, bên phải là cây mặc định.")

### Chỉ số đã đánh lừa chúng tôi

Phiên bản bake đầu tiên vượt qua mọi tiêu chí số và bị loại vì ngoại hình. Tán trông như một lớp gợn đều
gồm những đốm riêng lẻ: không có cấu trúc cành. Thủ phạm là chỉ số độ vụn của mép. Nó tăng lên
khi hình vẽ vỡ thành những điểm nhỏ, và bước dò tham số đã tối đa hoá nó đúng như được giao.

Ngoài độ vụn, chúng tôi thêm độ phủ của ô, kích thước chùm lá, tỉ lệ phần gỗ nhìn thấy và độ dày của phần đế thân cành.
Sau khi làm lại ô, độ vụn của tám biến thể lá vẫn là 0,81–0,86, và trong tán xuất hiện những vòng cung tối
của cành. Cũng khi đó tìm ra đường nối ánh sáng: tán bị chia dọc theo thân thành nửa tối và nửa sáng. Sau khi sửa,
chênh lệch độ sáng giữa hai nửa là 4,9% và 1,9% ở hai góc nhìn.

## Seed thay đổi điều gì

Seed chọn biến thể của cành, góc xoay, độ dài và vị trí của chúng trên các điểm tựa, cùng với độ uốn của thân. Cùng một seed
buộc phải cho ra cùng một mesh: ở hai lần import độc lập với seed 1207, SHA-256 của đỉnh và chỉ số trùng nhau,
với seed 3079 thì hash khác.

![Sáu cây bạch dương với các seed khác nhau](https://cthangover.ru/articles/birch-generator/seeds.jpg "Sáu seed ngẫu nhiên của bạch dương trung bình, cùng một góc nhìn. Đường viền tán và cách bố trí các lọn khác nhau, loài vẫn là một.")

![Mười sáu seed liên tiếp](https://cthangover.ru/articles/birch-generator/seeds.webp "Mười sáu seed của cùng một công thức, camera đứng yên. Độ uốn của thân, đường viền tán và các nhánh dưới thay đổi; chiều cao, chiều rộng và độ dày vẫn trong giới hạn của loài.")

Tự do của seed hoá ra lại là vấn đề. Chúng tôi đặt cho loài một biên dạng: chiều rộng tán cho phép ở mỗi tầng trong số mười tầng chia theo
chiều cao, tính trung bình trên ba góc nhìn. Hai seed dùng để dò công thức đều nằm trong biên dạng. Trong hai mươi
seed khác thì có tám nằm trong. Các trường hợp lệch tập trung ở hai chỗ: ở tầng 30–40% chiều cao, nơi tán bắt đầu đầy,
và ở phần ngọn.

Sửa mọi tầng thì sẽ làm các cây giống hệt nhau. Bộ sinh giờ chỉ giới hạn hai tầng đó. Nó
gom các điểm có lá trên những card đã đặt, đo độ trải theo ba hướng và
chỉ co giãn cành của tầng khi độ trải vượt ra ngoài giới hạn của công thức:

`mods_private/vegetation3d_base/src/Cosmo/Boughs/BoughTierFit.cs` (riêng tư)
```csharp
internal void Fit()
{
    var upperBase = height * .9f;
    heightScale = Math.Min(1, (height + bounds.LeaderRise - upperBase) / Math.Max(.001f, tip - upperBase));
    lowerScale = TierScale(height * .3f, height * .4f, bounds.LowerWidthMin, bounds.LowerWidthMax);
    upperScale = TierScale(upperBase, height, bounds.UpperWidthMin, bounds.UpperWidthMax);
}
```

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (riêng tư)
```json
"TierBounds": {
  "LowerWidthMin": 3.395,
  "LowerWidthMax": 3.66,
  "UpperWidthMin": 2.51,
  "UpperWidthMax": 3.12,
  "LeaderRise": 0.35
}
```

| Kiểm tra | Trước khi giới hạn | Sau |
| --- | ---: | ---: |
| Số seed nằm trong biên dạng trên 20 seed kiểm tra | 8 | 19 |
| Thay đổi lớn nhất về chiều rộng tầng ở seed được chọn 1207 | — | 2,13% |

![Hai seed không giới hạn tầng và có giới hạn](https://cthangover.ru/articles/birch-generator/tierfit.jpg "Seed 1967472521 và 1408719565: trong mỗi cặp, bên trái là không giới hạn tầng, bên phải là có. Số card và chiều cao như nhau, chỉ cách bố trí dịch đi. Mức chỉnh cố ý nhỏ: nhìn mắt thường hai cây gần như trùng nhau, chỉ phép đo chiều rộng tầng bắt được khác biệt.")

Trường hợp lệch còn lại là seed 1967472521: chiều rộng ở tầng 60–70% vượt dung sai (+18,78% với ±15%). Tầng này
bộ sinh không giới hạn, và chúng tôi để nguyên như vậy.

## Các mức chi tiết

Cây có ba mesh và một atlas xa. Các mức được mô tả trong công thức, không phải suy ra bằng cách đơn giản hoá mesh đã có.

| Mức | Tam giác | Thân | Card |
| --- | ---: | --- | --- |
| LOD0 | 2.604 | 468 tam giác: 26 vòng, 12 và 6 mặt | 409, trung bình 5,2 tam giác mỗi card |
| LOD1 | 1.114 | 138 tam giác: 11 vòng, 8 và 5 mặt | 409, trung bình 2,4 tam giác mỗi card |
| LOD2 | 479 | 44 tam giác: 7 vòng, 4 và 3 mặt | 304, trung bình 1,4 tam giác mỗi card |
| Atlas xa | hình chữ nhật | — | ảnh chụp model từ các phía |

Trong công thức, mỗi mức được đặt bằng tỉ lệ card giữ lại, số mặt của thân và giới hạn tam giác:

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (riêng tư)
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

Điểm chính ở đây là mức giữa. Ở mức này không card nào bị bỏ: cái được đơn giản hoá là hình dạng của chính card và thân cây.
Silhouette của tán và khối của nó vẫn như cũ, nên việc chuyển LOD0 → LOD1 gần như không thấy được. Điều này khác với lời khuyên
quen thuộc là giảm số card theo khoảng cách: “As a tree recedes into the distance, larger but fewer leaf clump
billboards can be used.” [1] Chúng tôi chỉ bỏ card ở mức thứ ba: còn lại 304 trong 409.

![Ba mức chi tiết](https://cthangover.ru/articles/birch-generator/lods.jpg "LOD0, LOD1 và LOD2 của bạch dương trung bình từ cùng một góc nhìn: 2.604, 1.114 và 479 tam giác.")

![Khung lưới của ba mức](https://cthangover.ru/articles/birch-generator/wire.jpg "Khung lưới của LOD0, LOD1 và LOD2. Ở hai mức đầu số card như nhau, chỉ mesh bên trong card thưa đi; ở mức thứ ba card to hơn và ít hơn.")

![Bốn card ở hai mức](https://cthangover.ru/articles/birch-generator/cards.jpg "Bốn card của tán: hình vẽ, mesh LOD0 chồng lên hình vẽ và mesh LOD1. Ở LOD0 card được cắt theo silhouette của cành và bị gấp, ở LOD1 nó gần như một tứ giác phẳng với cùng hình vẽ.")

Ở mức chất lượng cao trên map mới, các mốc chuyển như sau (đo trong game ngày 8 tháng 12 năm 2026, khoảng cách từ camera
tới gốc cây):

| Chuyển mức | Điểm giữa | Vùng trộn |
| --- | ---: | ---: |
| LOD0 → LOD1 | 26,9 m | 23,3–30,5 m |
| LOD1 → LOD2 | 50,2 m | 46,6–53,8 m |
| LOD2 → atlas xa | 72,8 m | 58,2–87,3 m |

Trong vùng trộn, cả hai mức đều được vẽ. Trong SpeedTree điều này làm như sau: “To cross-fade between LODs, two LOD models
are drawn simultaneously with differing alpha-test reference values.” [2] Cũng ở đó nêu cái giá:
ở giữa đoạn chuyển, cây trong suốt hơn mức cần thiết. Ở chúng tôi, hai mức liền kề chia pixel theo cùng một nhiễu,
và mỗi pixel thuộc về đúng một trong hai:

`mods_private/vegetation3d_base/shaders/plant_wind.gdshaderinc` (riêng tư)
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

Mức gần bỏ pixel khi nhiễu nhỏ hơn ngưỡng; mức tiếp theo bỏ nó trong trường hợp ngược lại.
Độ phủ tổng cộng trong đoạn chuyển vẫn đầy đủ, không cần sắp xếp.

![Một cây bạch dương ở sáu khoảng cách](https://cthangover.ru/articles/birch-generator/fade.jpg "Một cây bạch dương trên map ở 21, 27, 47, 60, 73 và 86 m; tiêu cự thu hẹp lại để cây chiếm cùng một kích thước trong khung hình. 27 và 47 m nằm trong vùng trộn của các mesh, 60–86 m là đoạn chuyển sang atlas xa. Với góc nhìn thông thường, ở những khoảng cách này cây nhỏ đi vài lần.")

## Cảnh xa

Xa hơn 73 m, cây là một hình chữ nhật với atlas góc nhìn, được chụp từ chính model đó ngay trong game
(`mods_private/terrain_base/src/Scatter/TerrainImpostor.cs`). Ở đây lộ ra hai lỗi không thấy được trong tree workshop.

**Atlas rỗng.** Sau khi chuyển thung lũng sang bạch dương mới, các tán ở xa biến mất: chỉ còn lại thân cây. Trong
các atlas góc nhìn, tán lá chỉ chiếm 0,53–0,68% diện tích. Để so sánh, cây sồi trong cùng lần chạy là 19,3%. Bước chụp
cho atlas đánh mất phần tán lá mảnh đã bake. Sau khi sửa cách chụp, độ phủ thành 8,05%, 9,47% và 9,77% với bạch dương non,
trung bình và già, và tán vẫn nhìn thấy được xa hơn 85 m.

**Đốm lấm tấm ở mép.** Ở 15 m, mép tán lá nhấp nháy từng pixel riêng lẻ: hình vẽ nhỏ, và ở khoảng cách xa, phép lấy mẫu
độ trong suốt khi thì rơi vào lá, khi thì rơi ra ngoài. Độ lệch mip cho độ trong suốt đã giảm số pixel
đơn lẻ trên khung hình từ 132 xuống 86 ở bạch dương trung bình và từ 215 xuống 144 ở cây già.

Ở chỗ nối giữa mesh và atlas xa, màu của tán khác nhau dưới 3 đơn vị ΔE vào giữa trưa và lúc chạng vạng, với cả
ba lứa tuổi. Atlas xa trông hơi tối hơn và thô hơn mesh; đoạn chuyển đi qua toàn bộ vùng
trộn và không gây giật.

![Mesh và atlas xa ở khoảng cách 65 m](https://cthangover.ru/articles/birch-generator/impostor.jpg "Một cây bạch dương từ 65 m qua ống kính tiêu cự dài: bên trái ép buộc LOD2, bên phải ép buộc atlas xa. Atlas thô và tối hơn, những lọn mảnh hoà thành đốm. Trong game, nó bắt đầu hiện ra từ 58 m và thay hoàn toàn mesh vào khoảng 87 m, khi với góc nhìn thông thường cây chỉ chiếm một phần nhỏ khung hình.")

![Lùm cây từ 40 m](https://cthangover.ru/articles/birch-generator/grove-40m.jpg "Lùm cây trên đồi từ 40 m, giữa trưa: 13 cây bạch dương thuộc ba lứa tuổi, cách bố trí mặc định của thung lũng.")

![Cùng lùm cây đó từ 80 m](https://cthangover.ru/articles/birch-generator/grove-80m.jpg "Cùng lùm cây đó từ 80 m. Ảnh chụp trên map cũ, nơi đoạn chuyển sang atlas xa kết thúc ở 78 m: tám cây trong khung hình đã được vẽ bằng atlas.")

## Vỏ cây

Thân cây là mesh duy nhất của cây mà mắt nhìn thấy, và ở cự ly gần, ba lớp của shader vỏ cây lo phần đó: màu, bản đồ normal và
bản đồ độ nhám có điểm sáng. Ở gần đất, màu bị tối đi, còn ở các chỗ phân nhánh, hoa văn được chiếu theo ba trục để
không bị kéo giãn ở chỗ nối.

Lớp thứ tư là parallax: độ cao bề mặt nằm trong kênh alpha của bản đồ normal, và shader dịch toạ độ
texture dọc theo tia nhìn. Ở mức chất lượng cao, đây là phép march năm bước có tinh chỉnh điểm cắt,
tầm tác dụng 10 m:

`mods_private/nature_base/src/NatureBarkShader.cs` (riêng tư)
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

Trên bạch dương, lớp này không cho kết quả gì, và ảnh chụp cho bài viết đã cho thấy điều đó. Độ sâu đi vào shader sau khi chia cho
kích thước ô vỏ cây:

`mods_private/vegetation3d_base/src/PlantPrepared.cs` (riêng tư)
```csharp
animatedBark.SetShaderParameter("bark_parallax_depth", source.Recipe.BarkParallaxDepth / source.Recipe.BarkUvMetres);
```

| Công thức | Độ sâu | Ô vỏ cây | Dịch chuyển trong toạ độ texture |
| --- | ---: | ---: | ---: |
| Bạch dương trung bình | 2 mm | 10 m | 0,0002 |
| Bạch dương già | 2 mm | 20,5 m | 0,0001 |
| Cây sồi | 8 mm | 1,2 m | 0,0067 |

| So sánh khung hình (1,08 triệu pixel) | Số pixel có khác biệt lớn hơn 8/255 |
| --- | ---: |
| Bạch dương già, parallax tắt và bật | 42 |
| Bạch dương trung bình, parallax tắt và bật | khoảng 340 |
| Bạch dương già, không có bản đồ normal và có nó | 87.550 |
| Cây sồi, parallax tắt và bật | khoảng 142.000 |

![Vỏ bạch dương và vỏ sồi không parallax và có parallax](https://cthangover.ru/articles/birch-generator/bark.jpg "Từ trái sang phải: thân bạch dương trung bình không parallax và có parallax, thân sồi không parallax và có parallax. Ở bạch dương hai khung hình trùng nhau, ở sồi các vết nứt có thêm độ sâu.")

![Gốc bạch dương già không có bản đồ normal và có nó](https://cthangover.ru/articles/birch-generator/bark-normal.jpg "Gốc bạch dương già từ 1,2 m: chỉ màu và màu kèm bản đồ normal. Độ nổi do bản đồ normal tạo ra, nhưng bản thân hoa văn ở khoảng cách này bị nhoè: một ô bị kéo giãn trên 20,5 m thân cây.")

Kết luận đơn giản: độ nổi của vỏ bạch dương hiện nay hoàn toàn nằm ở bản đồ normal, còn parallax ở bạch dương tuy được bật trong công thức
nhưng không có tác dụng. Để nó có tác dụng, trước hết cần loại vỏ có hoa văn mịn, ít nhất là ở phần gốc.

## Ba lứa tuổi

Một công thức cho cả lùm cây là chưa đủ: những cây cùng chiều cao để lộ bộ sinh rõ hơn những cành lặp lại. Bạch dương
non và bạch dương già được làm bằng chính cơ chế đó. Trong thung lũng chúng được trộn theo tỉ lệ 25%, 60% và 15%.

| Lứa tuổi | Chiều cao | Tam giác LOD0 / LOD1 / LOD2 | Khác biệt |
| --- | ---: | ---: | --- |
| Non | 6,1 m | 1.458 ở LOD0 | tán lá từ 1,7 m, sáng hơn cây trung bình, vỏ không có mảng tối |
| Trung bình | 12,3–12,6 m | 2.604 / 1.114 / 479 | tán hẹp, phần gốc tối ngắn |
| Già | 17,3–18,4 m | tới 4.820 / 2.010 / 696 | bảy nhánh khung dạng ống, tán khoảng 7 m, các lọn 1,0–1,6 m |

Bạch dương già lúc đầu được làm bằng cách phóng to cây trung bình, và cách đó không hiệu quả: một cột lớn trông như cái sào có
búi. Cây già có cấu tạo khác, nên nó có khung riêng: bảy nhánh dày dạng mesh và 28 nhánh cấp hai
— trên đó đã gắn sẵn các card. Độ lấp đầy của tán tăng từ 39,8–42,9% lên 60,3–67,9% trên năm seed và
sáu góc nhìn.

![Ba lứa tuổi ở cùng một tỉ lệ](https://cthangover.ru/articles/birch-generator/ages-scale.jpg "Bạch dương non, trung bình và già ở cùng một tỉ lệ: 6,1, 12,6 và 18,4 m; 1.458, 2.604 và 4.796 tam giác.")

![Chỗ khuyết của tán già trước và sau](https://cthangover.ru/articles/birch-generator/notch.jpg "Một đoạn tán già từ 10 m trước và sau khi thêm các nhánh cấp hai: khoảng trống cạnh thân chưa được lấp kín hoàn toàn.")

## Cái giá

Các phép đo trên RTX 4070 Ti, Forward+, luân phiên các phương án A–B–B–A.

| Phép đo | Trước | Cành bake |
| --- | ---: | ---: |
| Bàn thử 64 cây, thời gian GPU, trung vị (trước là phiên bản dùng sơ đồ nhánh) | 1,24–1,35 ms | 0,94 ms |
| Lần vào sân thung lũng (trước là bạch dương ban đầu) | 17,11 s | 16,62 s |

Trên lộ trình qua thung lũng với bạch dương mới, số draw call giảm 4,1%, thời gian GPU giảm 16,3%.

Atlas của cành là hai texture 4096 × 4096 cho mỗi loài, dùng chung cho mọi lứa tuổi và mọi seed.

## Toàn bộ công thức

Toàn bộ cây được mô tả trong một file. Dưới đây là công thức của bạch dương trung bình, không lược bỏ: thân, các tầng của tán, các biến thể
của cành, các mức chi tiết, vỏ cây và giới hạn của các tầng.

`mods_private/temperate_plants_pack/models3d/temperate_plants/birch_baked_column.plant` (riêng tư) · 354 dòng · 7.5 KB · tải xuống: https://cthangover.ru/articles/birch-generator/birch_baked_column.plant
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

## Những gì còn lại

- Một seed trong hai mươi vượt ra ngoài biên dạng ở tầng mà bộ sinh không giới hạn.
- Atlas xa tối hơn và thô hơn mesh. Đoạn chuyển mượt, nhưng vẫn có khác biệt.
- Tán cây trong thung lũng ở 10 m lệch về độ lấp đầy so với tree workshop tới 4 điểm phần trăm.
- Ở chỗ khuyết của tán già, bầu trời ít đi (91% → 48% trong đoạn đối chứng), nhưng bản thân chỗ khuyết vẫn nhìn thấy.
- Parallax của vỏ bạch dương không nhìn thấy, còn phần gốc của cây già ở gần bị nhoè: hoa văn bị kéo giãn trên 10–20 m thân cây.
- Thông và vân sam làm theo cách đó hiện chưa đạt được như bạch dương: với 6 nghìn tam giác, ở cự ly gần vẫn thiếu
  chi tiết. Cơ chế thì chung, chỉ có hình vẽ cành cho cây lá kim là phải khác.

## Tài liệu tham khảo

1. David Whatley. [GPU Gems 2, Chapter 1. Toward Photorealism in Virtual Botany](https://developer.nvidia.com/gpugems/gpugems2/part-i-geometric-complexity/chapter-1-toward-photorealism-virtual-botany). NVIDIA Developer. truy cập ngày 2026-12-08.
   - Trích dẫn: “The trunk and primary branches of a tree should be modeled as 3D meshes. Secondary branches can be simulated with billboards to add visual complexity.”
   - Trích dẫn: “As a tree recedes into the distance, larger but fewer leaf clump billboards can be used.”
2. Alexander Kharlamov, Iain Cantlay, Yury Stepanenko. [GPU Gems 3, Chapter 4. Next-Generation SpeedTree Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-4-next-generation-speedtree-rendering). NVIDIA Developer. truy cập ngày 2026-12-08.
   - Trích dẫn: “Alpha to coverage works well for antialiasing what would otherwise be 1-bit transparency cutouts.”
   - Trích dẫn: “When a leaf is lit from behind, the major contribution is not reflected light; instead, the major contribution to the illumination is from transmitted light.”
   - Trích dẫn: “To cross-fade between LODs, two LOD models are drawn simultaneously with differing alpha-test reference values.”
   - Ủng hộ kết luận của chúng tôi: “at some points during a transition, the overall tree is still more transparent than we would like”
3. Tiago Sousa. [GPU Gems 3, Chapter 16. Vegetation Procedural Animation and Shading in Crysis](https://developer.nvidia.com/gpugems/gpugems3/part-iii-rendering/chapter-16-vegetation-procedural-animation-and-shading-crysis). NVIDIA Developer. truy cập ngày 2026-12-08.
   - Trích dẫn: “we divide animation into two parts: (1) the main bending, which animates the entire vegetation along the wind direction; and (2) the detail bending, which animates the leaves”
   - Trích dẫn: “We approximate this term by using an artist-made subsurface texture map”
