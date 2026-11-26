# Hiệu ứng trạng thái

`turn_battle_base` lưu các hiệu ứng chiến đấu như cường hóa, suy yếu và choáng trong hàng đợi riêng của từng nhân vật. Mã chiến đấu lấy hàng đợi qua `StatusEffectService.Of(character)`.

## Định nghĩa JSON

Định nghĩa này có trong `mods/turn_battle_base/status_effects/status_effects.json`. Đặt `Kind: status_effect` và đưa các định nghĩa vào `Items`.

```json
{
  "Kind": "status_effect",
  "Items": [
    {
      "Id": "effect/physics/stun",
      "Name": "status/",
      "Description": "",
      "Icon": "characters/effects/stun",
      "Type": "Stun",
      "Duration": 3,
      "Actions": "basic/stun"
    }
  ]
}
```

| Trường | Ý nghĩa |
|---|---|
| `Id` | ID duy nhất của định nghĩa. |
| `Name`, `Description` | Tên hiển thị và mô tả. Dùng khóa có bản dịch trong tệp bản địa hóa của bản mod. |
| `Icon` | Biểu tượng hiệu ứng trong nhóm tài nguyên `characters`. |
| `Type` | `Buff`, `Debuff` hoặc `Stun`. Lõi chiến đấu có thể dùng `HasStun()` để bỏ lượt của nhân vật bị choáng. |
| `Duration` | Số lần đếm ở đầu lượt. Giá trị bằng hoặc nhỏ hơn 0 giữ hiệu ứng đến khi bị gỡ bằng lệnh. |
| `Actions` | ID triển khai `IStatusActions` đã đăng ký. |

## Hàng đợi và thời hạn

- `Add(id, duration)` tra định nghĩa, gọi `OnApply` và thêm một thể hiện. Đối số dương thay cả `Duration` và `RemainingTurns`. ID không xác định trả về `false`.
- `OnTurnStart()` gọi xử lý đầu lượt của từng hiệu ứng. Với hiệu ứng có thời hạn và bộ đếm dương, hàm giảm `RemainingTurns` đi một. Khi bộ đếm về 0, hàm gọi `OnFinalAction` và bỏ hiệu ứng.
- `OnTurnEnd()` gọi xử lý cuối lượt. Bộ đếm giảm vào đầu lượt.
- `Remove(id)` gọi `OnRemove` rồi bỏ hiệu ứng đầu tiên khớp ID. `ClearAll()` gọi `OnRemove` cho mọi hiệu ứng rồi xóa sạch hàng đợi.
- `OnDealDamage` và `OnTakeDamage` truyền sát thương gây ra và nhận vào theo tham chiếu qua các bộ xử lý theo thứ tự hàng đợi.
- `ActiveStatusEffects` trả về bản sao của danh sách. `Copy(newOwner)` sao chép hiệu ứng cùng bộ đếm, dùng chung các bộ xử lý và gọi `OnApply` cho chủ mới.

## Hành vi tùy chỉnh

Triển khai `IStatusActions` trong một bản mod phụ thuộc vào `turn_battle_base`. Khi nạp mod, hệ thống dùng `StatusActionsConsumer` để đăng ký triển khai và hủy đăng ký khi dỡ mod. Giá trị `ID` của lớp phải khớp với `Actions` trong định nghĩa. Với cùng ID, hệ thống dùng triển khai được đăng ký đầu tiên.

```csharp
using Cthangover.Core.Cards.StatusEffect;
using Cthangover.Core.Characters;

public sealed class GuardStatusActions : IStatusActions
{
    public string ID => "example/guard";

    public void OnApply(Character target) { }
    public void OnTurnStart(Character target) { }
    public void OnTurnEnd(Character target) { }
    public void OnDealDamage(Character source, Character target, ref int damage) { }
    public void OnTakeDamage(Character target, Character source, ref int damage)
    {
        damage /= 2;
    }

    public void OnRemove(Character target) { }
    public void OnFinalAction(Character target) { }
    public void ModifyAttributes(CharacterAttributes attributes) { }
}
```

Các hàm xử lý của `basic/stun` có sẵn đều để trống. Lõi chiến đấu nhận biết loại `Stun` qua `HasStun()`. Với hiệu ứng thay đổi thuộc tính, thêm logic áp dụng vào hệ thống chiến đấu sử dụng hiệu ứng đó.
