# Vấn đề còn lại

846/846 script có mã C# và 271/271 gói tin từ client có nơi nhận. Hai con số này không có nghĩa là máy chủ đã ngang Java. Các mục dưới đây là phần còn thiếu, còn khác, hoặc chưa kiểm chứng được. Giới hạn của 71 tệp AI cuối nằm trong [conversion-71.tsv](conversion-71.tsv).

## Chưa kiểm chứng

- **Chưa thử với client High Five.** Mọi kết quả đến từ kiểm thử tự động và client TCP mô phỏng. Mọi cửa sổ, kể cả pet, tàu, Olympiad, bảng cộng đồng và lệnh GM, chưa được hiển thị trên client thật.
- **Animation kỹ năng.** Thứ tự và thời điểm gói đã khớp Java trong kiểm thử, chưa được xác nhận bằng mắt trên client. Khi dùng kỹ năng lúc đang chạy, Java gửi StopMove, máy chủ này thì chưa. Quái chết biến mất ngay, Java giữ xác vài giây.
- **Chưa đo tải.** Bài thử nhiều người dùng tối đa 18 nhân vật trong một thế giới. Mọi phiên dùng chung một khóa.

## Hệ thống chưa có hoặc còn giản lược

| Phần | Hiện trạng | Ảnh hưởng |
|---|---|---|
| Geodata | Không có. Tầm nhìn luôn thông, NPC đi đường thẳng | Quái và lính có thể đánh hoặc đi xuyên tường |
| Boss của các đợt trước (Core, Queen Ant, Orfen, Etis) | Vẫn nằm trong phiên riêng | Mỗi người chơi gặp một bản thể riêng, không chung sát thương |
| Quái thường và quái do quest gọi ra | Vẫn nằm trong phiên riêng | Người khác không thấy. Quái không tự đánh khi chỉ có pet tới gần. Buff từ thế giới chung chưa đổi sát thương nhận từ nhóm quái này |
| Tiếp cận mục tiêu | Nhân vật tự chạy tới khi đánh, dùng kỹ năng hoặc nhặt đồ, theo đường thẳng và xa nhất 2500. Chưa áp dụng khi nói chuyện với NPC và kỹ năng ném xuống đất | Có thể chạy xuyên vật cản |
| Vũ khí | Nhân vật luôn được coi là có vũ khí khởi đầu | Điều kiện theo vũ khí đang cầm chưa chính xác |
| Chiếm pháo đài bằng cờ | Chưa có. Trận kết thúc sau 60 phút | Pháo đài không đổi chủ qua trận đánh. Công thành lâu đài thì có đổi chủ |
| Hiệu ứng kỹ năng | 64 tên hiệu ứng của kỹ năng người chơi học được chưa có mã | Phần tác dụng đó của kỹ năng không xảy ra |
| Cubic, CP, bẫy, Decoy, tích năng lượng | Chưa có | Kỹ năng liên quan không có tác dụng đầy đủ |
| Kỹ năng gọi dấu ấn xuống đất (Symbol of Noise, Day of Doom, Anti-Summoning Field) | Dấu ấn hiện đúng chỗ nhưng không tác động quanh nó | Kỹ năng gần như vô dụng |
| Sweep trên NPC chung | Chưa có | Spoil được nhưng không lấy được đồ |
| PvP ngoài chiến trường | Chưa có cờ PvP, ép đánh và karma | Người chơi chỉ đánh nhau được trong công thành, đấu tay đôi, đấu trường và Olympiad |
| Chính xác, né tránh của NPC | Chưa tính | Tỷ lệ trúng khác Java |
| Công thành clan hall | Chưa có trận đánh | Hall tranh đoạt không đổi chủ |
| Câu cá, Festival of Darkness, vũ khí nguyền rủa | Chưa có | Cửa sổ xếp hạng câu cá không có tên ai, điểm lễ hội luôn là 0, không vũ khí nguyền rủa nào xuất hiện |
| Thương nhân Mammon | Chưa được sinh ra | Không gặp được |
| Underground Coliseum, Loto | Chưa có | Bấm vào không có phản hồi |
| Vitality, giờ Nevit | Chưa có | Kinh nghiệm thấp hơn Java khi còn vitality |
| Đánh tàu khi đang ở trên tàu | Trận bị dừng | Không đánh được từ trên khí cầu |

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

Gõ các lệnh này sẽ nhận câu trả lời rằng lệnh không tồn tại: đổi tên, đổi giới tính, geodata, hàng rào, người chơi giả, pforge, công cụ HWID/IP, premium, điểm PC Cafe và điểm game, sự kiện, debug, camera, unspawnall/respawnall, vitality/karma/PvP/CP, use_item, setconfig, nạp lại script, dựng vùng, showdoors, cw_*, công thành clan hall, move_defenders, mammon_respawn.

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
- **Kỹ năng của NPC ngoài tầm:** NPC tiến tới mục tiêu. Java chỉ từ chối.

## Giữ nguyên hạn chế của Java

- Heart of Infinity Defence dùng vùng 200032 và đường đi của Soul Wagon 22523. Cả hai không có trong dữ liệu gốc.
- Thông báo trạng thái Ekimus là hàm TODO rỗng trong Java.
- Tully Workshop: CUBE_68 dùng tọa độ x=12527, có thể là lỗi gõ trong bản gốc.
- Plains of the Lizardmen: phép thứ hai của nấm bị từ chối khi phép đầu chưa xong.
- Fafurion được cứu nhưng không có quà. NPC 18485 giữ phần thưởng không có bảng rơi đồ trong dữ liệu gốc. Bài thử dùng bảng tạm để kiểm tra đúng người nhận.
- Turek Orcs không bỏ chạy ngoài thực tế, vì dữ liệu spawn không có điểm chạy tới. Bài thử tự thêm điểm này.
- Sứ giả lâu đài ở lại tới một giờ sau khi ký, vì hẹn giờ ngắn không thay được hẹn giờ đang chạy.
- Class Master tắt theo cấu hình gốc. Bật trong Data/world/config/ClassMaster.xml. convert.py chép lại tệp này từ nguồn Java, nên hãy sửa ở config/ClassMaster.xml của nguồn nếu muốn giữ thay đổi.
