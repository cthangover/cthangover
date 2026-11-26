# Chiêu mộ sau chiến thắng

Bản mod tùy chọn `recruiting` quản lý danh sách kẻ địch đã thua có thể gia nhập đội người chơi. Nó cung cấp bảng chiêu mộ, quản lý danh sách và dữ liệu lưu, đồng thời xử lý `CharactersDefeatedEvent` trên bus sự kiện.

## Quy tắc chiêu mộ

Ở màn hình chiến thắng, `turn_battle_base` phát `characters_defeated` với `source` là `battle` và các ID mẫu bị đánh bại trong `character_ids`. Hệ thống khác có thể phát cùng sự kiện có kiểu. Bộ xử lý trước hết chép máu sau trận của người đã chiêu mộ trong đội về danh sách.

Hệ thống bỏ qua mẫu bị thiếu, mẫu có `RecruitmentChance` bằng hoặc dưới 0 và mẫu đã có trong danh sách. Khi mọi điều kiện đúng, số ngẫu nhiên từ 1 đến 100 phải nhỏ hơn hoặc bằng `RecruitmentChance`. `werewolf_girl_1` trong `cthangover_game` được đặt là 50.

Điều kiện `enslave` kiểm tra người chơi có `slave_master` trong `SkillData` chung của ván hiện tại. Phép thử dùng tỷ lệ đặt trên mẫu nhân vật.

## Danh sách và đội hình

`Recruit` có `ID` cá thể, `CharacterID` mẫu và túi thuộc tính `Properties`. `RecruitingData.Instance.Add(id, characterID)` trả mục đã có nếu mẫu đó nằm trong danh sách. Mục mới bắt đầu với `Health = 10` và chạy `ConfigureRecruit`.

Thêm người trong bảng chiêu mộ sẽ tạo hoặc dùng lại hồ sơ nhân vật rồi đưa vào đội chiến đấu. `RecruitPartyBridge` đồng bộ máu giữa hồ sơ và danh sách. Rời đội chiến đấu vẫn giữ hồ sơ và tiến độ. Xóa khỏi danh sách sẽ xóa cả mục trong đội và hồ sơ.

`NutritionBehaviour` lưu `FullnessTime`. Nếu không ăn trong hơn `24 * 4 * 60` nhịp trò chơi, nhân vật mất một điểm máu mỗi nhịp khi máu vẫn dương.

## Điều kiện và hành vi tùy chỉnh

Trong mod khác, khai báo `recruiting>=0.1.0` trong `depends`. Triển khai `IRecruitCondition` để thêm điều kiện và `IRecruitBehaviour` cho khởi tạo, cập nhật định kỳ và dọn dẹp. `RecruitConditionConsumer` và `RecruitBehaviourConsumer` đăng ký khi nạp và gỡ đăng ký khi dỡ mod. Mọi điều kiện phải đúng. Mỗi hành vi nhận mọi người trong danh sách.

```csharp
public interface IRecruitCondition
{
    string Id { get; }
    bool CanRecruit(Character enemy, RuntimeData runtime);
}

public interface IRecruitBehaviour
{
    string Id { get; }
    void ConfigureRecruit(Recruit recruit, RuntimeData runtime);
    void OnTick(Recruit recruit, RuntimeData runtime, long currentTick);
    void OnRemove(Recruit recruit, RuntimeData runtime);
}
```

## Dữ liệu lưu và nhân vật cốt truyện

Bản mod ghi `Recruits` vào ô `recruiting`. Nạp ván dùng danh sách và thuộc tính đã lưu mà không chạy lại `ConfigureRecruit`. Ván mới xóa danh sách.

Để đưa nhân vật cốt truyện vào đội, dùng `party.add` của `characters_base`. Ví dụ có trong kịch bản Murakami. Lệnh thông báo chỉ hiện tin nhắn. Các lệnh này dùng dữ liệu đội hình cốt truyện.

```scenario
action party.add id=Murakami
action character.send_notification type=Murakami
```

- [Nhân vật](../characters/)
- [Kỹ năng](../skills/)
- [Sự kiện mod](../events/)
- [Dữ liệu lưu](../save/data-model.md)
