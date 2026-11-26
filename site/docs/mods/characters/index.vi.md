# Nhân vật và thẻ hành động

`characters_base` nạp mẫu nhân vật, thẻ hành động, chân dung và dữ liệu đội hình. Dùng ID ổn định để tham chiếu nhân vật từ kịch bản, bản đồ và trận đấu.

## Định nghĩa nhân vật

Đặt mẫu trong `Items` của JSON có `Kind: character`. Bộ nạp tìm tệp theo loại và mod nạp sau có thể ghi đè cùng ID. Ví dụ là `wolf_1` từ `cthangover_game`.

```json
{
  "Kind": "character",
  "Items": [
    {
      "Id": "wolf_1",
      "Name": "characters/enemies/wolf",
      "Image": "characters/enemies/wolf_1",
      "Behaviour": "base",
      "Level": 1,
      "Point": 1,
      "Health": 15,
      "Defence": 0,
      "Attack": 4,
      "Exp": 5,
      "RecruitmentChance": 0,
      "Actions": [
        "physics/attack",
        "physics/defence"
      ],
      "Loot": [
        {
          "ItemId": "food/wolf_meat",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        },
        {
          "ItemId": "resource/branches",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        }
      ]
    }
  ]
}
```

| Trường | Ý nghĩa |
|---|---|
| `Id`, `Name` | ID duy nhất và khóa bản địa hóa tên hiển thị. |
| `Image` | ID chân dung trong nhóm hình `characters`. |
| `Behaviour`, `Level` | ID hành vi như `base` và cấp ban đầu. |
| `Health`, `Defence`, `Attack`, `Point` | Máu, phòng thủ, tấn công và điểm hành động ban đầu. Máu và điểm ít nhất là 1. |
| `Exp` | Giá trị kinh nghiệm. Với kẻ địch, đây là phần thưởng thắng trận. |
| `RecruitmentChance` | Xác suất dùng trong hệ thống chiêu mộ tùy chọn. |
| `Actions` | ID các thẻ hành động có thể dùng. ID không tìm thấy sẽ bị bỏ qua. |
| `Loot` | Chiến lợi phẩm gồm `ItemId`, `MinCount`, `MaxCount`, `Probability`. ID vật phẩm là khóa hợp nhất. |

## Hình ảnh và dữ liệu thêm

`Image` có thể gồm tiền tố `characters/` và bỏ đuôi tệp. Hình đại diện đối thoại dùng định nghĩa riêng. Đặt `Charset` thành ID trong `charsets/` để có hình đi bộ RPG. Nếu bỏ qua, RPG có thể tìm hình phù hợp với đường dẫn chân dung.

Các trường bổ sung được nhập vào `CharacterAttributes.Properties`. Giá trị đơn giữ kiểu, còn mảng và đối tượng lưu thành văn bản JSON. `stats_base` có thể đọc `Stats` và `Traits`, các hệ thống khác có thể dùng trường riêng.

## Thẻ hành động

Mỗi ID trong `Actions` trỏ tới thực thể `Kind: action` riêng. `Type` đặt mục tiêu: `ToSelf` là người dùng, `ToAlias` là đồng minh, còn `ToEnemy` là đối thủ. `physics/attack` đi kèm nằm trong `characters_base`.

```json
{
  "Kind": "action",
  "Items": [
    {
      "Id": "physics/attack",
      "Name": "characters/action/physics_attack/name",
      "Description": "characters/action/physics_attack/description",
      "Image": "characters/actions/physics_attack",
      "Type": "ToEnemy",
      "Values": [
        "RequiredPoint=1",
        "Attack=1.0",
        "AttackType=Physics"
      ]
    }
  ]
}
```

`Values` chứa chuỗi `Key=Value`. Factory tách ở dấu `=` đầu và bộ thực thi đọc các trường nó hỗ trợ. Thẻ `Passive` cấp cờ như `IgnoreArmor=true`. Thẻ `Active` có thể dùng từ bảng nhân vật. `ActiveCooldown` và `LastUsed` lưu thời gian chờ.

## Dữ liệu lúc chạy và đội hình

`CharacterFactory.Get(id)` trả null nếu thiếu mẫu. Nếu tìm thấy, nó sao chép nhân vật và `CharacterAttributes`. `Character.Copy()` dùng chung danh sách hành động và đồ rơi, nên hãy coi chúng là dữ liệu mẫu. Gọi riêng `ActionCharacterFactory.Get(id)` trả bản sao thẻ.

`Attribute.Value` là giá trị hiện có, còn `BaseValue` là giá trị đầu để tính tỷ lệ như `Percent`. Gán `Value` sẽ phát `OnChange` cả khi giá trị bằng nhau. Thuộc tính sao chép có đăng ký sự kiện riêng. Bộ thực thi trận trả kết quả và thay đổi trong `ChangedAttributes`.

`CharacterData` lưu hồ sơ nhóm và đội chiến đấu. Dùng `action party.add id=Murakami` để thêm bạn đồng hành nếu có mod tương ứng. Trình sửa nhân vật chỉnh tên bản địa hóa, chân dung, hình đi bộ, thuộc tính chiến đấu và thẻ hành động.

- [Hình đại diện](../avatars/)
- [Bản đồ RPG](../rpg/)
- [Chỉ số và trang bị](../stats/)
- [Chiến đấu](../battle/)
- [Công cụ phát triển](../editor_tools/)
