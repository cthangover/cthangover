# Các mod đi kèm và tài liệu tham khảo

Bảng liệt kê các bản mod cấp cao trong danh mục công khai. Bộ mod kích hoạt các mod đã chọn và các phần phụ thuộc. Sau khi cài, bạn có thể thêm mod vào bộ sưu tập.

Thẻ Tài liệu trong Mod và bộ sưu tập hiển thị `docs/<language>.md` nếu bản mod cung cấp tệp đó. Cột cuối dẫn tới tài liệu liên quan trên website.

| Bản mod | Công dụng | Tham khảo |
|---|---|---|
| `audio_base` | Engine âm thanh: nhạc theo cảnh, hiệu ứng âm thanh và âm nền trên các bus riêng có âm lượng riêng, cùng trình phát nhạc bám theo cảnh hiện tại. | [Hướng dẫn](../musics/) |
| `avatar_base` | Hình đại diện có thể tái sử dụng, được điều khiển bằng các thiết lập sẵn có tên và độc lập với công nghệ kết xuất. | [Hướng dẫn](../avatars/layers.md) |
| `avatar_layers` | Hiển thị hình đại diện ghép từ các lớp ảnh PNG và điều khiển chúng bằng các thiết lập sẵn. | [Hướng dẫn](../avatars/layers.md) |
| `battle_formulas` | Kỹ năng chiến đấu viết bằng dữ liệu: công thức sát thương và hồi máu dựa trên chỉ số của hai bên, chi phí tài nguyên, xuyên khiên và choáng — không cần mã, cùng một kỹ năng chạy được trên mọi lõi chiến đấu. | [Hướng dẫn](../stats/) |
| `card_battle` | Hệ thống chiến đấu bằng thẻ bài: chọn thẻ nhân vật rồi kéo các thẻ hành động của họ vào mục tiêu. Xây trên Turn Battle Base; trận chiến của Cthangover. | [Hướng dẫn](../battle/) |
| `catalog_export` | Xuất mục danh mục | [Hướng dẫn](../editor_tools/) |
| `characters_base` | Engine nhân vật: anh hùng, đồng đội và kẻ địch với chỉ số chiến đấu cùng thẻ hành động, bảng hành động nhân vật và chân dung hội thoại. | [Hướng dẫn](../characters/) |
| `characters_editor` | Sửa các nhân vật của mod khi game đang chạy: tên bằng mọi ngôn ngữ, chân dung, sprite đi bộ cho bản đồ RPG, chỉ số và hành động chiến đấu. Mỗi lần lưu lập tức tới với game đang chạy. | [Hướng dẫn](../editor_tools/) |
| `classic_rpg_pack` | Bộ luật giả tưởng cổ điển viết thành dữ liệu, dùng ngay được: sáu thuộc tính, ba lớp, ô trang bị, trang bị và bốn kỹ năng theo công thức. RPG Plus được dựng trên nền này. | [Hướng dẫn](../stats/) |
| `cooking` | Căn bếp của Cthangover: học công thức, nấu ăn tại bàn bếp home_kitchen và để mắt tới khẩu phần của đội. | [Hướng dẫn](../items/) |
| `crafting` | Các trạm chế tạo biến nguyên liệu thành vật phẩm: trạm và công thức đều là dữ liệu thuần, và kịch bản nào cũng mở được trạm bằng một lệnh duy nhất. | [Hướng dẫn](../crafting/) |
| `cthangover_game` | Nội dung cốt truyện của Cthangover: cảnh, kịch bản, nhân vật, vật phẩm, nhiệm vụ và bản đồ thế giới của đêm tồi tệ mà Marao trải qua. Phần máy móc nằm trong các mod engine. | [Hướng dẫn](../collections/) |
| `cthangover_murakami` | Một tuyến truyện của Cthangover: đi theo con thú lảng vảng trong thị trấn tới cuộc gặp Murakami — gồm kịch bản, nhân vật và biểu cảm của cô, nhiệm vụ trong nhật ký và các trận chiến. | [Hướng dẫn](../collections/) |
| `debug_client` | Kết nối máy khách MCP với phiên trò chơi để kiểm tra trạng thái và chạy các lệnh phát triển. | [Hướng dẫn](../../core/debug-host.md) |
| `dialog_base` | Engine hội thoại: hộp hội thoại với chân dung và các lựa chọn, cùng ngôn ngữ .scenario mà mọi trò chơi trong bộ sưu tập dùng để kể câu chuyện của mình. | [Hướng dẫn](../scenes/scenarios/) |
| `editor_tools` | Bộ công cụ tương thích gồm trình biên tập cảnh, kịch bản, bản đồ, tương tác, ánh sáng, cảnh Godot và xuất danh mục. | [Hướng dẫn](../editor_tools/) |
| `effects_base` | Hiệu ứng cảnh và môi trường liên tục: hồ sơ hạt có thể sửa và bộ phát mở rộng cho lá, đom đóm, tuyết, mưa, bụi. | [Hướng dẫn](../effects/) |
| `effects_editor` | Tạo hiệu ứng môi trường với bản xem trước trực tiếp rồi đặt chúng lên bản đồ. | [Hướng dẫn](../effects/) |
| `equipment` | Trang bị mặc được cho mọi game có chỉ số: ô trang bị là dữ liệu, vật phẩm trở thành trang bị nhờ các khóa JSON của chính nó, và phần cộng của đồ đang mặc chảy ngay vào bảng chỉ số, trận chiến, phép kiểm và điều kiện. | [Hướng dẫn](../stats/) |
| `exploration_base` | Chia sẻ các ô đã khám phá giữa bản đồ 2D và 3D. Mỗi chế độ xem tự tính tầm nhìn và vẽ bản đồ. | [Hướng dẫn](../rpg/) |
| `expressions_base` | Biểu thức số dùng chung với hàm và toán tử do mod định nghĩa. | [Hướng dẫn](../scenes/scenarios/expressions.md) |
| `ff_battle` | Hệ thống chiến đấu mang phong cách RPG máy chơi game cổ điển: đội của bạn, kẻ địch và một menu lệnh — Attack, Items, Defend, Escape. Trận chiến của RPG Plus. | [Hướng dẫn](../battle/) |
| `fog2d_base` | Tính tầm nhìn có xét đến tường chắn và ghi nhớ các vùng địa hình đã khám phá. | [Hướng dẫn](../rpg/) |
| `fog2d_editor` | Dùng biểu mẫu và cọ vẽ để chỉnh tầm nhìn, độ đục của lớp sương và vùng đã khám phá ban đầu. | [Hướng dẫn](../editor_tools/) |
| `interactive_base` | Các đối tượng có thể nhấp cho cảnh bằng hình ảnh: một hình riêng đặt đè lên nền, ánh sáng nổi khi rê chuột và một cú nhấp khởi chạy kịch bản. | [Hướng dẫn](../interactives/) |
| `interactive_editor` | Trình sửa tương tác | [Hướng dẫn](../editor_tools/) |
| `items_base` | Vật phẩm và túi đồ: vật phẩm là gì, bảng túi đồ, những gì được lưu, và các lệnh kịch bản để trao, lấy và kiểm tra vật phẩm. | [Hướng dẫn](../items/) |
| `items_editor` | Sửa các vật phẩm của mod khi game đang chạy: tên và mô tả bằng mọi ngôn ngữ, giá, hình ảnh, loại và hành động khi dùng. Game hiển thị thay đổi ngay khi lưu. | [Hướng dẫn](../editor_tools/) |
| `junior_reaper_paper_grief` | Cuộc điều tra của một quản lý hồi sinh mới vào nghề: khám xét cối xay, đặt lại thế giới và tìm nguyên nhân khiến người lính gác liên tục chết. | [Hướng dẫn](../collections/) |
| `light_editor` | Trình sửa ánh sáng | [Hướng dẫn](../time/) |
| `live2d_base` | Runtime Live2D Cubism cho C#: những nhân vật vẽ biết thở, chớp mắt và chuyển động theo vật lý, diễn các chuyển động và biểu cảm mà họa sĩ đã tạo ra. | [Hướng dẫn](../scenes/scenarios/actions/catalog.md) |
| `locale_atlas` | Vẽ mọi khóa dịch của mọi mod: mỗi ngôn ngữ khai báo gì, các khóa được dùng ở đâu, và cái gì không ổn — khóa thiếu, rỗng, chưa khai báo hoặc trùng lặp cùng các vấn đề mã hóa. | [Hướng dẫn](../locale/) |
| `locale_editor` | Cửa sổ bản dịch: liệt kê mọi văn bản mà một ngôn ngữ còn thiếu, nhập và lưu vào tệp bản địa hóa của mod. | [Hướng dẫn](../locale/) |
| `map2d_base` | Bản đồ địa hình dựng sẵn hiển thị vùng đã khám phá, hướng của người chơi và các điểm đánh dấu. | [Hướng dẫn](../scenes/) |
| `map2d_editor` | Chỉnh các lớp bản đồ dựng sẵn, điểm có tên và vùng đã khám phá bằng biểu mẫu. | [Hướng dẫn](../editor_tools/) |
| `map_base` | Engine bản đồ thế giới: một bức tranh toàn màn hình về thế giới với các địa điểm để đi lại; kịch bản mở, đóng, ẩn và hiện chúng theo tiến triển câu chuyện. | [Hướng dẫn](../map/) |
| `map_battle` | Các cuộc giao tranh theo lượt diễn ra ngay trên bản đồ 2D hiện tại. | [Hướng dẫn](../battle/) |
| `map_battle_editor` | Thiết lập nhân vật tham chiến, ô đứng và kỹ năng cho trận đấu 2D theo lượt, rồi chạy thử với khả năng khôi phục trạng thái. | [Hướng dẫn](../editor_tools/) |
| `map_editor` | Trình sửa bản đồ | [Hướng dẫn](../map/) |
| `menu_base` | Menu chính: bắt đầu hoặc tiếp tục game, chọn một trong các game đã cài, tải bản lưu và đổi ngôn ngữ, âm thanh, cài đặt hiển thị. | [Hướng dẫn](../collections/) |
| `mod_manager` | Màn hình Mod và bộ sưu tập: cái nào đã cài, mỗi mod làm gì, cài đặt và cập nhật từ danh mục trực tuyến, và mỗi game làm sẵn được ghép từ những mod nào. | [Hướng dẫn](../collections/) |
| `music_pack` | Nhạc dùng chung cho mọi game: 22 bản nhạc với danh sách phát khám phá, chiến đấu và menu chính; game có thể thay danh sách phát mà vẫn giữ nguyên tên bản nhạc. | [Hướng dẫn](../musics/) |
| `my_novel_game` | Nội dung của mẫu tiểu thuyết: thị trấn chiều tối, quán bar và ngôi nhà nối nhau bằng các lựa chọn. Copy nó, đổi tên, rồi nuôi lớn câu chuyện của riêng bạn từ ba địa điểm này. | [Hướng dẫn](../collections/) |
| `npc_barks_base` | Chạy đồng thời các kịch bản nền, hiển thị bong bóng hội thoại và cho NPC phản ứng với những câu nói nghe được. | [Hướng dẫn](../scenes/scenarios/background.md) |
| `perf_overlay` | Hiển thị thời gian xử lý khung hình, bộ đếm tài nguyên và thông tin chẩn đoán của phép thử hiện tại. | [Hướng dẫn](../testing/) |
| `quests_base` | Engine nhiệm vụ: các nhiệm vụ có bước đánh số mà kịch bản khởi đầu, đưa tiến và kết thúc, cùng bảng nhật ký hiển thị chúng. | [Hướng dẫn](../quests/) |
| `recruiting` | Kẻ địch bị đánh bại có thể bị bắt sau chiến thắng và sau đó chiến đấu cho phía người chơi; khi chờ trong danh sách tuyển mộ, chúng sống theo quy tắc riêng. | [Hướng dẫn](../recruiting/) |
| `resource_atlas` | Vẽ ra mod nào dùng tài nguyên của mod nào và mỗi liên kết có được depends bảo trợ hay không — bắt các phụ thuộc chưa khai báo và các bên cung cấp trùng nhau mà thứ tự depends nào cũng không phân thắng bại được. | [Hướng dẫn](../testing/) |
| `rpg` | Thế giới ô đi lại được theo phong cách RPG Maker: di chuyển theo lưới bằng WASD, sự kiện bằng E/F, dịch chuyển, chạm trán ngẫu nhiên; bản đồ là một cảnh bình thường của trò chơi. | [Hướng dẫn](../rpg/) |
| `rpg_editor` | Sửa bản đồ RPG của engine rpg khi game đang chạy: bảng đối tượng theo hình dạng, bản đồ ở hai phép chiếu, vị trí đặt (của mod khác dưới dạng bản vá), va chạm, điểm xuất hiện, liên kết dịch chuyển và trận gặp. Lưu xong thế giới cập nhật ngay. | [Hướng dẫn](../editor_tools/) |
| `rpg_object_editor` | Sửa đối tượng RPG (bề mặt, tường, vật phẩm, nhân vật) khi game đang chạy: biểu mẫu theo hình dạng, hình ảnh, ô chiếm, điểm neo, tương tác và kế thừa. Xem trước từ trên xuống và isometric do chính game vẽ. Đối tượng của mod khác được sửa dưới dạng bản vá trong mod của bạn. | [Hướng dẫn](../editor_tools/) |
| `rpg_plus_game` | Một RPG nhỏ nhưng trọn vẹn: phần mở đầu chọn class, bí ẩn của làng và khu rừng, chế tạo, mua bán, hoang mạc và chiến đấu theo lượt — chỉ dữ liệu và kịch bản. | [Hướng dẫn](../collections/) |
| `scenario_editor` | Trình sửa kịch bản | [Hướng dẫn](../editor_tools/) |
| `scenario_studio` | Bảng gắn bên cạnh trò chơi đang chạy, cho tạm dừng, đi từng bước và chỉnh sửa kịch bản đang chơi: điểm ngắt, khởi động lại với hoàn tác trạng thái, chỉnh sửa trực tiếp vào mod hoặc lớp riêng của từng game. | [Hướng dẫn](../editor_tools/) |
| `scenario_tools_base` | Tệp kịch bản, cú pháp và mô hình đồ thị dùng chung. Không có cửa sổ riêng. | [Hướng dẫn](../editor_tools/) |
| `scene_builder` | Trình dựng cảnh | [Hướng dẫn](../editor_tools/) |
| `scene_editor` | Trình sửa cảnh | [Hướng dẫn](../editor_tools/) |
| `schema_base` | Cho phép mọi mod mô tả hành động kịch bản, lệnh DSL và trường dữ liệu của mình dưới dạng dữ liệu; các công cụ dựng biểu mẫu, bộ chọn và phép kiểm tra từ những mô tả này. | [Hướng dẫn](../schemas/) |
| `schema_tools` | Cửa sổ Trình sửa dữ liệu và bảng lệnh: sửa mọi thực thể đã mô tả bằng biểu mẫu và dựng các dòng kịch bản đã kiểm tra từ lược đồ của các mod. | [Hướng dẫn](../schemas/) |
| `shell2d_base` | Khung nơi mọi game 2D được vẽ lên: khung xem nền, thanh công cụ, các khe bảng điều khiển và thông báo — mod nội dung sẽ lấp đầy chúng. | [Hướng dẫn](../editor_tools/) |
| `skills_base` | Bộ sưu tập thẻ kỹ năng của người chơi: kỹ năng mở ra khả năng trong các cơ chế khác, cấp thẻ hành động chiến đấu và cộng dồn thành hiệu ứng bộ sưu tập. | [Hướng dẫn](../skills/) |
| `stat_checks` | Một lệnh kịch bản, check: tung chỉ số của nhân vật cộng xúc xắc so với độ khó và rẽ nhánh câu chuyện theo thành bại. | [Hướng dẫn](../stats/) |
| `stats_base` | Bộ máy chỉ số cho mọi thể loại: chỉ số, nguyên mẫu và đặc tính là dữ liệu, công thức cho các con số phái sinh, bảng nhân vật, cấp và chỉ số tiêu hao — được trao cho chiến đấu nguyên vẹn. | [Hướng dẫn](../stats/) |
| `tile_isometric_base` | Vẽ các bản đồ ô ở một góc nghiêng, thành lưới hình thoi 2:1, khiến nhà cửa và cây cối đứng dậy khỏi mặt đất. Một trong hai chế độ xem của Tile Rendering. | [Hướng dẫn](../rpg/) |
| `tile_render_base` | Nền tảng chung đằng sau bản đồ ô: biến bản mô tả bản đồ đã chuẩn bị thành hình ảnh; góc nhìn do một mod kết xuất nhỏ nằm phía trên quyết định. | [Hướng dẫn](../rpg/) |
| `tile_topdown_base` | Vẽ các bản đồ ô thẳng từ trên xuống, trên lưới ô vuông, theo phong cách các game nhập vai 2D cổ điển. Một trong hai chế độ xem của Tile Rendering; RPG Plus dùng nó. | [Hướng dẫn](../rpg/) |
| `time_base` | Đồng hồ trong game, ngày và đêm: cảnh thay đổi diện mạo theo giờ, đèn và cửa sổ chiếu sáng chúng, và đèn cầm tay trợ giúp sau khi trời tối. | [Hướng dẫn](../time/) |
| `tools_base` | Biểu mẫu, tệp, bản dịch và giao diện dùng chung cho trình biên tập. Không có cửa sổ riêng. | [Hướng dẫn](../editor_tools/) |
| `town_pack` | Bối cảnh dựng sẵn cho câu chuyện ở thị trấn nhỏ: ba tấm nền là lối vào thị trấn, tiền sảnh ngôi nhà và quán bar về đêm, kèm âm thanh không khí quán bar. Bên trong không có cốt truyện. | [Hướng dẫn](../collections/) |
| `trading` | Cửa hàng dưới dạng dữ liệu và cửa sổ giao dịch với hai túi đồ: hàng của thương nhân bên này, túi của người chơi bên kia, còn tiền là một vật phẩm bình thường. | [Hướng dẫn](../trading/) |
| `turn_battle_base` | Nền tảng của mọi trận chiến theo lượt: khởi đầu từ kịch bản, cảnh chiến đấu, thắng và thua, kinh nghiệm và chiến lợi phẩm — người chơi đánh thế nào là việc của một hệ thống chiến đấu riêng. | [Hướng dẫn](../battle/) |
| `ui_base` | Lớp giao diện mà mọi game dùng chung: thanh công cụ, menu trong game, biểu tượng lưu, thông báo và diện mạo thống nhất của bảng điều khiển, nút bấm, danh sách. | [Hướng dẫn](../editor_tools/) |
| `validator` | Kiểm tra mọi mod mà không cần chạy game: tham chiếu hỏng, lệnh kịch bản lạ, tham số sai, phụ thuộc còn thiếu — báo cáo mỗi lần khởi động game. | [Hướng dẫn](../testing/) |
| `village_pack` | Vật thể RPG và hình riêng dùng chung: bề mặt, cây, nhà, phòng, thùng, sprite đi bộ, hình chiến đấu, quái tuyết và hồ sơ khí quyển chỉnh sửa được. | [Hướng dẫn](../rpg/) |

## Trò chơi và bộ công cụ

Các bộ sưu tập sau khai báo `kind: game` trong `collections/<id>/collection.json`.

- `aquatic_demo`
- `cthangover`
- `gloom_demo`
- `junior_reaper_paper_grief`
- `nature_biomes_demo`
- `nature_demo`
- `novel_template`
- `ognishchanin`
- `rpg_plus`

`frontend` cung cấp trình đơn chính, còn `dev_tools` nhóm công cụ biên soạn. Gói tương thích không có mã nguồn `editor_tools` ghép bảy công cụ. Bộ sưu tập cũng có thể chọn từng công cụ. `tools_base` cung cấp giao diện và dịch vụ tệp dùng chung. `scenario_tools_base` thêm mô hình tệp và đồ thị kịch bản.

`rpg__battles` và `turn_battle_base__quests` là các phần tích hợp được nạp khi có đủ mod cần thiết. Fixture thử nghiệm như `test_defaults_and_patches` và `test_integrations` nằm trong `tests/fixtures/mods/` và cần kích hoạt chế độ thử nghiệm.

- [Bộ sưu tập](../collections/)
- [Tích hợp](../src/integrations.md)
- [Kiểm thử](../testing/)
