# Vấn đề còn lại

Con số 846/846 chỉ đếm hai thư mục `ai` (299) và `quests` (547) của Java. Ngoài hai thư mục đó, bộ nguồn còn có:

| Thư mục | Đã có | Ghi chú |
|---|---:|---|
| `instances` | 31/31 | 27 phụ bản trong Ports. Ice Queen's Castle và ba Pailaka do Quests/Instance.cs xử lý trong phiên riêng |
| `conquerablehalls` | 0/6 | Trận đánh giành clan hall |
| `events` | 0/11 | Theo cấu hình gốc chỉ LuckyPig được bật |
| `custom` | khoảng 1/23 | Phần lớn tắt theo cấu hình gốc |

271/271 gói tin từ client có nơi nhận. Các con số này không có nghĩa là máy chủ đã ngang Java. Giới hạn của 71 tệp AI cuối nằm trong [conversion-71.tsv](conversion-71.tsv).

## Chưa kiểm chứng

- **Chưa thử với client High Five.** Mọi kết quả đến từ kiểm thử tự động và client TCP mô phỏng. Mọi cửa sổ, kể cả pet, tàu, Olympiad, bảng cộng đồng và lệnh GM, chưa được hiển thị trên client thật.
- **Animation kỹ năng.** Thứ tự và thời điểm gói đã khớp Java trong kiểm thử, chưa được xác nhận bằng mắt trên client. Khi dùng kỹ năng lúc đang chạy, Java gửi StopMove, máy chủ này thì chưa.
- **Điều kiện và hiệu ứng kỹ năng.** Mỗi kỹ năng chủ động ở cấp cao nhất đã được áp thử lên người và quái mà không phát sinh lỗi. Phép thử đó không chứng minh con số nào cũng khớp Java. Hình cubic, bẫy và xác quái chưa được nhìn trên client.
- **Chưa đo tải.** Một thế giới đủ quái có khoảng 46.000 đối tượng. Khi không có người chơi, 10 phút mô phỏng mất khoảng 6 giây trên máy phát triển. Chưa đo với nhiều người chơi cùng lúc. Mọi phiên dùng chung một khóa.
- **Geodata thật.** Bài thử dùng địa hình tự tạo theo định dạng `.l2j`. Chưa chạy với bộ geodata đầy đủ.

## Hệ thống chưa có hoặc còn giản lược

| Phần | Hiện trạng | Ảnh hưởng |
|---|---|---|
| Geodata | Đã đọc tệp `.l2j`. Bộ nguồn không kèm tệp nào. Vùng thiếu tệp coi như đất phẳng, không vật cản, giống Java | Không có tệp thì chỉ cửa đóng mới chặn đường |
| Tìm đường | Dùng cách tìm theo ô. Tệp pathnode (PathFinding 1 và 3) chưa đọc, hai giá trị đó cũng dùng cách theo ô | Đường đi có thể khác Java khi có nhiều đường dài bằng nhau |
| Tên bắn | Tầm nhìn chỉ được xét khi bắt đầu đánh, không xét lại khi tên tới nơi | Mục tiêu nấp kịp vẫn trúng đòn |
| Hàng rào GM, hiển thị lưới geodata | Chưa có | Lệnh addfence và geogrid không tồn tại |
| Quái do quest gọi ra ở ngoài đồng | Vẫn nằm trong phiên riêng. Trong phụ bản dùng chung thì mọi người cùng thấy | Người khác không thấy quái quest của bạn |
| NPC hội thoại không thuộc script dùng chung | Mỗi phiên có một bản, giống hệt nhau, đứng yên | Không ảnh hưởng lối chơi |
| Krateis Cube, Cabal Buffer, Warpgate | Còn chạy trong phiên riêng | Đấu trường Krateis chưa có nhiều người |
| Tiếp cận mục tiêu | Chưa tự chạy tới khi nói chuyện với NPC và với kỹ năng ném xuống đất | Người chơi phải tự đi tới |
| Vũ khí | Kỹ năng nay xét đúng vũ khí đang cầm. Một phần quest cũ vẫn dùng cách tính riêng của phiên | Sát thương của vài quest có thể lệch |
| Chiếm pháo đài bằng cờ | Kỹ năng cắm cờ đã đổi được chủ pháo đài. Chưa có nơi nào trao lá cờ chiến đấu 9819 sau khi hạ các chỉ huy | Trong trận thật chưa ai lấy được cờ, nên trận thường vẫn kết thúc sau 60 phút |
| Hiệu ứng kỹ năng | Fishing, Pumping, Reeling, ChangeFishingMastery chưa có mã, vì chưa có câu cá. OutpostCreate, OutpostDestroy, TakeTerritoryFlag đi qua mã tiền đồn và cờ lãnh địa riêng. Lucky và Debuff chỉ là dấu hiệu | 5 trong 1.173 kỹ năng học được còn thiếu tác dụng |
| Công thức chiến đấu | Chưa có mức giảm sát thương theo chênh lệch cấp với quái và hệ số cân bằng theo nghề | Sát thương còn lệch Java ở các trường hợp này |
| Cubic, bẫy, tích năng lượng | Đã có. Không được lưu khi thoát game. Cubic và bẫy chỉ đánh người chơi khi luật hiện có cho phép | Đăng nhập lại phải gọi lại |
| Decoy | Chưa có | Kỹ năng gọi hình nhân không có tác dụng |
| Kỹ năng gọi dấu ấn xuống đất (Symbol of Noise, Day of Doom, Anti-Summoning Field) | Dấu ấn hiện đúng chỗ nhưng không tác động quanh nó | Kỹ năng gần như vô dụng |
| PvP và karma | Có cờ PvP, karma, rơi đồ, mất kinh nghiệm. Chưa có AntiFeed, thông báo và phần thưởng PvP tùy chỉnh, bộ đếm hạ người trong công thành. Sự kiện ON_PLAYER_KARMA_CHANGED và ON_PLAYER_PVP_KILL chưa được phát | Các phần này tắt theo cấu hình gốc, trừ bộ đếm công thành |
| Công thành clan hall | Chưa có trận đánh. Đấu giá, tiền thuê, chức năng, cửa và trang quản lý đã có | Hall tranh đoạt không đổi chủ |
| Câu cá, Festival of Darkness, vũ khí nguyền rủa | Chưa có | Cửa sổ xếp hạng câu cá không có tên ai, điểm lễ hội luôn là 0, không vũ khí nguyền rủa nào xuất hiện |
| Thương nhân Mammon | Chưa được sinh ra | Không gặp được |
| Underground Coliseum, Loto | Chưa có | Bấm vào không có phản hồi |
| Nevit's Advent Blessing | Chưa có. Vitality đã cộng kinh nghiệm | Không có thời gian ban phước |
| Chỉ số chưa nơi nào đọc | weightPenalty, breath, atkCountMax, skillMastery, movementVuln, bowMpConsumeRate, fishingExpertise | 23 kỹ năng học được thiếu một phần tác dụng |
| Quá tải | Chưa bị chậm khi mang nặng | Mang bao nhiêu cũng chạy như thường |
| Dimensional Rift, cưới, bán hàng khi thoát, tự chơi, lính đánh thuê lâu đài, tiếp tế pháo đài | Chưa có | Không dùng được |
| Quái champion, premium, PC Cafe | Chưa có, tắt theo cấu hình gốc | Không có |
| Đánh tàu khi đang ở trên tàu | Trận bị dừng | Không đánh được từ trên khí cầu |

## Cấu hình .ini

Máy chủ đọc các tệp trong Data/world/config/ini. Trong 1.097 khóa mà Java đọc, khoảng 400 khóa có tác dụng. Khóa còn lại thuộc hệ thống chưa có, hoặc chưa được nối. Những khóa dễ nhầm:

- PetHpRegenMultiplier, PetMpRegenMultiplier, các khóa AggroDistanceCheck, BossDrop và AntiFeed không có tác dụng.
- AutoLootSlotLimit, AltAllowClansAtWar cho liên minh, danh vọng vùng pháo đài, và nhiều khóa Olympiad (ngày thi, chu kỳ tùy chỉnh, giới hạn cường hóa, đồ cấm) cũng vậy.
- Thời gian hồi sinh quái đi theo riêng từng loại được ghi trong mã.

## Gói tin chỉ được nhận

Các gói này có nơi nhận nhưng không làm gì thêm. Phần lớn là vì Java cũng vậy.

| Gói | Vì sao |
|---|---|
| MOVE_WITH_DELTA, REQUEST_PLEDGE_EXTENDED_INFO | Java đọc rồi bỏ qua |
| REQUEST_EX_CHANGE_NAME, REQUEST_PCCAFE_COUPON_USE | Java chỉ ghi log |
| GAME_GUARD_REPLY, REQUEST_HARDWARE_INFO | Được ghi nhận, không có gì dựa vào |
| Ba gói trả lời tuyên chiến, dừng chiến, đầu hàng | Không nơi nào hỏi câu này, nên bị từ chối |
| REQUEST_EX_2ND_PASSWORD_VERIFY, REQUEST_EX_2ND_PASSWORD_REQ | Mật khẩu thứ hai tắt theo cấu hình gốc và chưa có mã |
| REQUEST_CURSED_WEAPON_LOCATION | Chưa có hệ thống vũ khí nguyền rủa |
| BR_EVENT_RANKER_LIST | Java trả về toàn số 0 |

- Cửa hàng điểm (PrimeShop) có mã nhưng đóng theo cấu hình gốc. Chưa có tệp cấu hình để mở. Chưa có cách nạp điểm trong game.
- Quà dimensional có mã nhận quà. Cũng như Java, không nơi nào trong game tặng quà này.
- Hành động báo cáo bot (65) chưa có.

## Lệnh GM chưa có

Gõ các lệnh này sẽ nhận câu trả lời rằng lệnh không tồn tại: đổi tên, đổi giới tính, geogrid, hàng rào, người chơi giả, pforge, công cụ HWID/IP, premium, điểm PC Cafe và điểm game, sự kiện, debug, camera, unspawnall/respawnall, vitality/karma/PvP/CP, use_item, setconfig, nạp lại script, dựng vùng, showdoors, cw_*, công thành clan hall, move_defenders, mammon_respawn.

- //delete trên NPC có sẵn chỉ có tác dụng tới khi khởi động lại máy chủ.
- //pledge dismiss bị từ chối khi clan còn giữ lâu đài, pháo đài, hall hoặc liên minh.

## Clan, công thành và bảng cộng đồng

- Lịch công thành, đăng ký, trận đánh và đổi chủ lâu đài đã có. Chưa có circlet lâu đài và trang của NPC 36478.
- Clan tuyên chiến hai chiều được đánh dấu là kẻ địch trên client. Chưa có điểm danh vọng khi hạ người ngoài chiến trường.
- Kho clan theo cấu hình gốc: chỉ người đứng đầu được rút.
- Kỹ năng riêng của từng đội con trong clan chưa tách.
- Bảng cộng đồng chưa có bán hàng, giảm cấp, premium và đấu giá. Các phần này tắt theo cấu hình gốc. Tìm đồ rơi chưa hiện dòng spoil.

## Chưa có bài thử riêng

Pet chăm sóc chủ (BabyPet), golem công thành, lời mời hồi sinh, xuống thú cưỡi ở độ cao trên 10.000.

## Khác với Java có chủ đích

Java có lỗi rõ ràng hoặc dùng biến chung giữa các tổ đội. Bản C# sửa như sau:

- **Four Sepulchers:** số lăng suy ra từ NPC quản lý. Java hỏi vùng của người còn đứng ngoài nên luôn nhận 0. Người gác cửa được đặt lại khi vào, vì trong Java tổ đội thứ hai bị kẹt.
- **Hall of Erosion, Hall of Suffering, Heart of Infinity, Seed of Destruction:** cờ tiến độ nằm trong từng phụ bản. Java để ở cấp script nên hai nhóm chạy cùng lúc sẽ ảnh hưởng nhau.
- **Hall of Erosion Defence:** bộ hẹn giờ quan tài không còn dừng vì con trỏ null.
- **Last Imperial Tomb:** tạo NPC báo động ở đại sảnh. Java không có chỗ nào sinh NPC này nên trận không bắt đầu được.
- **Dragon Valley Parades:** quái dẫn đầu 18969–18971 cũng biến mất ở cuối đường. Java không đăng ký các ID này nên đoàn quái đứng lại mãi.
- **Thời gian kết thúc phụ bản:** Java trộn mili giây với phút ở một nhánh. Bản C# dùng đúng đơn vị.
- **Cái chết do NPC khác gây ra:** script được báo. Java bỏ qua sự kiện này.
- **Venom:** script tự sinh boss. Dữ liệu ghi rằng việc này do script làm, nhưng script Java không làm.
- **Lính công thành:** lính lâu đài không còn bị gán cho pháo đài gần nhất. Trong Java, lỗi này khiến chúng đánh chính chủ thành.
- **Kỹ năng dẫn phép (Volcano, Cyclone, Raging Waves, Gehenna, Soul Sucking):** mỗi nhịp gây sát thương như mô tả kỹ năng. Java không bao giờ áp dụng phần này nên các phép đó không gây hại.
- **Đầu hàng trong chiến tranh clan:** cần quyền tuyên chiến. Java cho mọi thành viên làm.
- **Giờ công thành:** chủ thành chỉ chọn được 16 giờ hoặc 20 giờ. Java so theo đồng hồ 12 giờ nên cũng nhận 4 giờ và 8 giờ sáng.
- **Điều kiện biến hình do NPC dùng kỹ năng:** xét trên người bị biến hình. Java xét trên NPC nên luôn từ chối.
- **Kỹ năng của NPC ngoài tầm:** NPC tiến tới mục tiêu. Java chỉ từ chối.
- **Clan hall:** người thua đấu giá luôn được trả tiền. Chỉ nhận cấp và kỹ năng có trên trang. Chỉ người đứng đầu clan được hủy giá. Lệnh GM đổi chủ hall sẽ hủy phiên đấu giá đang chạy.
- **Thông báo karma:** hiện giá trị mới. Java hiện giá trị cũ.
- **Quest khi hạ quái:** quest được báo ngay để vật phẩm rơi cùng lúc với đồ thường. Java báo sau 2,5 giây. Script AI vẫn chờ 2,5 giây.
- **//geo_can_move:** kiểm tra đường đi thật. Java kiểm tra tầm nhìn.

## Giữ nguyên hạn chế của Java

- Rim Kamaloka khóa vào lại theo ngày. Nornil's Garden gỡ luôn buff vừa trao khi vào.
- Ngục lâu đài cho từng người vào một phụ bản riêng, dù đòi hỏi phải có tổ đội.
- Nói chuyện với Katenar khi chưa nhận Q65, hoặc hạ Ranku's Scapegoat, gây lỗi null trong script. Lỗi được ghi log và máy chủ chạy tiếp.
- Heart of Infinity Defence dùng vùng 200032 và đường đi của Soul Wagon 22523. Cả hai không có trong dữ liệu gốc.
- Thông báo trạng thái Ekimus là hàm TODO rỗng trong Java.
- Tully Workshop: CUBE_68 dùng tọa độ x=12527, có thể là lỗi gõ trong bản gốc.
- Plains of the Lizardmen: phép thứ hai của nấm bị từ chối khi phép đầu chưa xong.
- Fafurion được cứu nhưng không có quà. NPC 18485 giữ phần thưởng không có bảng rơi đồ trong dữ liệu gốc. Bài thử dùng bảng tạm để kiểm tra đúng người nhận.
- Turek Orcs không bỏ chạy ngoài thực tế, vì dữ liệu spawn không có điểm chạy tới. Bài thử tự thêm điểm này.
- Sứ giả lâu đài ở lại tới một giờ sau khi ký, vì hẹn giờ ngắn không thay được hẹn giờ đang chạy.
- Class Master tắt theo cấu hình gốc. Bật trong Data/world/config/ClassMaster.xml. tools/convert.py chép lại tệp này từ nguồn Java, nên hãy sửa ở config/ClassMaster.xml của nguồn nếu muốn giữ thay đổi.
