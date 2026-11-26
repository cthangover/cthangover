# Chỉ số, lớp nhân vật, phép kiểm tra và trang bị

`stats_base` lưu chỉ số nhân vật. `stat_checks` dùng chỉ số trong kịch bản, `equipment` thêm điểm cộng từ trang bị, còn `battle_formulas` dùng chỉ số trong chiến đấu. RPG Plus dùng các luật mẫu trong `classic_rpg_pack`.

## Chỉ số

Trong tệp JSON, đặt `Kind: stat` và mảng `Items`. Các mục sau định nghĩa sức mạnh cơ bản, máu tính từ công thức và lượng mana mà hành động có thể tiêu hao.

```json
{
  "Kind": "stat",
  "Items": [
    { "Id": "str", "Name": "classic/stat/str", "Default": 5, "Min": 1 },
    { "Id": "hp", "Name": "classic/stat/hp", "Formula": "12 + vit * 3 + level * 2", "Min": 1, "Binds": "health" },
    { "Id": "mp", "Name": "classic/stat/mp", "Formula": "int * 2 + level * 2", "Min": 0, "Pool": true }
  ]
}
```

`Binds` chép giá trị đã tính vào một thuộc tính chiến đấu: `health`, `attack`, `defence` hoặc `point`. `Group` và `Order` sắp xếp các dòng trong bảng nhân vật. `Hidden` ẩn dòng.

## Lớp nhân vật và đặc tính

`archetype` định nghĩa giá trị hoặc công thức chỉ số ban đầu, đặc tính và hành động học khi lên cấp. Ví dụ rút gọn lớp chiến binh từ `classic_rpg_pack`.

```json
{
  "Kind": "archetype",
  "Items": [
    {
      "Id": "classic/warrior",
      "Name": "classic/archetype/warrior",
      "Stats": { "str": "7 + level * 2", "vit": "6 + level * 2" },
      "Traits": [{ "Stat": "hp", "Percent": 10 }],
      "Learnings": [{ "Level": 1, "Action": "classic/power_strike" }]
    }
  ]
}
```

Trò chơi tìm giá trị lần lượt trong `Stats` của nhân vật, `Stats` của lớp, `Formula` và `Default`. Sau khi cộng điểm thưởng vĩnh viễn, trò chơi áp dụng đặc tính theo `(giá trị + tổng Add và Formula) × (1 + tổng Percent / 100)` rồi giới hạn trong `Min` và `Max`. Nhân vật, lớp và trang bị đều có thể cấp đặc tính. Bản mod khác có thể bổ sung qua `ITraitSource`.

Công thức hỗ trợ số học, so sánh, `&&`, `||`, `!`, `cond ? a : b` và các hàm `min`, `max`, `floor`, `ceil`, `round`, `abs`, `sqrt`, `clamp`, `rand(lo, hi)`, `chance(p)`, `if(c, a, b)`. Chia cho 0 hoặc đọc biến chưa biết sẽ cho 0. Trình kiểm tra có thể báo tên chưa biết.

## Trang bị

`equip_slot` liệt kê các loại được nhận trong `Accepts`. Trong mục `Kind: item`, `Equip` đặt loại, `Traits` thêm điểm cộng khi đeo, và `Archetypes` có thể giới hạn lớp sử dụng. Đặt `ItemAction: action/equip` để trang bị vật phẩm từ túi đồ.

```json
{
  "Kind": "equip_slot",
  "Items": [{ "Id": "weapon", "Name": "classic/slot/weapon", "Accepts": ["sword", "staff", "dagger"] }]
}
```

Thuốc có thể dùng `ItemAction: action/stat_up` với `"StatUp": { "str": 1 }` để tăng chỉ số vĩnh viễn.

## Hành động chiến đấu

Đây là đoạn trích từ các mục `Kind: action`. `a.*` chỉ nhân vật ra đòn và `b.*` chỉ mục tiêu. Công thức đọc được các chỉ số và giá trị chiến đấu như `hp`, `hp_max`, `attack`, `defence`, `point`.

```json
{
  "Id": "classic/fireball",
  "Type": "ToEnemy",
  "Values": ["RequiredPoint=1", "Cost=mp:4", "Pierce=1", "Formula=a.mag * 2 + rand(1, 6)"]
}
```

`RequiredPoint=1` dùng một điểm hành động. `Cost=mp:4` dùng bốn mana, `Pierce=1` bỏ qua lớp phòng thủ tiêu hao và `Effect=heal` chuyển sang hồi phục. `State`, `StateTurns` và `StateChance` xác định hiệu ứng trạng thái, thời hạn và xác suất theo phần trăm. Hai lõi `card_battle` và `ff_battle` dùng chung được những định nghĩa này.

## Kịch bản

Ví dụ dùng luật cổ điển và nhân vật `rpg_hero` từ RPG Plus. `stat.exp` mặc định cấp kinh nghiệm cho cả đội. Với `give=1`, `equip.put` cấp vật phẩm rồi mới trang bị.

```scenario
action stat.archetype id=classic/rogue who=rpg_hero
action stat.add stat=cha value=1 who=rpg_hero
action stat.exp value=20
action equip.put item=classic/dagger who=rpg_hero give=1

check cha 10 who=rpg_hero else=snub -> :gift
when "level(rpg_hero) >= 3" -> :veteran else=rookie
select "choice/prompt"
option "choice/bluff" "if=stat(rpg_hero, cha) >= 6" -> :bluff
option "choice/dagger" "if=equipped(rpg_hero, 'classic/dagger')" -> :threat
option "choice/leave" -> :leave
```

`check` cộng kết quả xúc xắc và điểm thưởng vào chỉ số, rồi rẽ nhánh theo độ khó. Lệnh ghi `check_value`, `check_roll`, `check_bonus`, `check_total`, `check_dc`, `check_stat`, `check_result`. Dùng `quiet=1` để ẩn dòng mặc định và `dice=none` để so sánh với ngưỡng cố định. `option` ẩn mục có `if` sai và bỏ qua lượt chọn nếu mọi mục đều bị ẩn. `stat(...)`, `level(...)`, `archetype(...)`, `equipped(...)` cũng dùng được trong điều kiện khác.

## Thiết lập bộ mod và bảng nhân vật

Trong `settings` của `collection.json`, `stats.player` xác định nhân vật được gọi là `player`. Khi lớp không có `ExpCurve`, trò chơi dùng `stats.exp_curve`. `stats.leveling: all` cho phép nhân vật chưa có lớp lên cấp. `checks.dice` đặt loại xúc xắc mặc định cho `check`. Khi không đặt, lệnh dùng `d20`.

Nút quyển sách mở bảng nhân vật gồm đội hình, cấp, kinh nghiệm, chỉ số và trang bị. Bản mod C# có thể thêm mục qua `ISheetSection`. Chạy `--game=rpg_plus --new` để chọn lớp và kiểm tra sức hút trong phần mở đầu rồi dùng cùng nhân vật trên bản đồ và khi chiến đấu. Nội dung nằm trong `mods/rpg_plus_game`.
