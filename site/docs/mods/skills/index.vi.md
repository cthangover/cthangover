# Kỹ năng

`skills_base` định nghĩa các kỹ năng có thể sưu tầm. Bảng kỹ năng hiển thị thẻ kỹ năng, hiệu ứng của bộ sưu tập và thẻ hành động nhận được khi có kỹ năng.

## Định nghĩa kỹ năng

Ví dụ có trong `mods/cthangover_game/characters/skills/slave_master.json`. Bộ nạp thực thể đọc tệp JSON có `Kind: skill` và mảng `Items`.

```json
{
  "Kind": "skill",
  "Items": [
    {
      "Id": "slave_master",
      "Name": "characters/skills/slave_master_name",
      "Description": "characters/skills/slave_master",
      "Image": "characters/skills/slave_master",
      "Type": 1,
      "Rare": 3,
      "Effects": [
        { "Key": "characters/skills/effects/recruit", "Value": 10, "Percent": true }
      ]
    }
  ]
}
```

| Trường | Ý nghĩa |
|---|---|
| `Id` | ID duy nhất dùng để tra cứu và lưu trò chơi. |
| `Name`, `Description` | Khóa bản địa hóa cho tên và mô tả. |
| `Image` | Hình minh họa lấy từ nhóm tài nguyên `characters/skills`. |
| `Type` | Loại thẻ: `Active` (`0`), `Passive` (`1`) hoặc `ForCharacter` (`2`). Bảng dùng trường này để nhóm các thẻ. |
| `Rare` | Độ hiếm quyết định khung thẻ: `Common` (`0`), `Uncommon` (`1`), `Rare` (`2`), `Epic` (`3`) hoặc `Legendary` (`4`). |
| `GrantsAction` | ID tùy chọn của thẻ hành động được cấp cùng kỹ năng. |
| `Effects` | Các hiệu ứng dạng số tùy chọn khi sở hữu kỹ năng. |

## Hiệu ứng bộ sưu tập

`SkillEffectAggregator` cộng `Value` theo từng `Key` trên tất cả kỹ năng đang sở hữu. `Key` cũng xác định nhãn trong tệp bản địa hóa. Dùng cùng đơn vị cho một khóa. `Percent: true` hiển thị dấu `%`. Kỹ năng trong ví dụ hiển thị tỷ lệ chiêu mộ `+10%`. Hệ thống trò chơi có thể đọc và áp dụng các tổng này.

## Cấp kỹ năng

`SkillService.GrantSkill(id)` tra định nghĩa, ghi kỹ năng vào `SkillData` và thêm thẻ vào kho hành động nếu có `GrantsAction`. Người chơi có thể gán thẻ đó cho nhân vật trong bảng hành động nhân vật. Cấp lại cùng kỹ năng sẽ giữ nguyên kho. Dịch vụ ghi cảnh báo nếu gặp ID không xác định.

Trong kịch bản, dùng hành động sau để cấp kỹ năng trong ví dụ.

```scenario
action character.add_skill skill_id=slave_master
```
