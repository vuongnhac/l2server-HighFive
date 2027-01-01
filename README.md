# High Five Local • workspace • C# / .NET 8

Bản chuyển từng phần từ L2J_Mobius_CT_2.6_HighFive. Có thể dùng client thử nghiệm riêng hoặc chạy kiểm thử không cần đồ họa. Các đợt trước kiểm tra trên Linux, đợt cuối kiểm tra trên Windows 11. Chưa thử với client High Five chính thức.

## Cấu trúc thư mục

| Thư mục | Nội dung |
|---|---|
| Session | Phiên của từng người chơi: di chuyển, đánh, vật phẩm, lưu trữ |
| Network | Máy chủ TCP, mã hóa, gói tin |
| World | Thế giới dùng chung: AI, kỹ năng, công thành, phụ bản, geodata |
| Clans, Quests | Clan và khung chạy quest của phiên |
| Ports | Script chuyển thủ công. Ports/Field là script ngoài đồng |
| Scripts | Quest và AI do tools/convert.py sinh ra, không sửa tay |
| Data | Dữ liệu game và cấu hình. Data/geodata để tệp geodata |
| Tests | Kiểm thử C#. Tests/Tcp là kiểm thử qua mạng bằng Python |
| tools | Bộ sinh mã và dữ liệu. Chạy từ thư mục HighFive |
| docs | Tiến độ, báo cáo, phần còn thiếu. docs/history là báo cáo cũ |

## Đợt chiến trường, sự kiện và lệnh GM (31/12/2026)

- Biến hình đổi bảng kỹ năng, có kỹ năng hủy biến hình.
- Cờ pháo đài, công thành clan hall, vũ khí nguyền rủa, Mammon, Festival, câu cá, Dimensional Rift, Monster Race, Loto, Underground Coliseum, Krateis nhiều người, lính đánh thuê, Nevit, Decoy, dấu ấn đất.
- Cưới, bán hàng khi thoát, tự chơi, premium, PC Cafe, champion, 11 sự kiện và toàn bộ lệnh GM. Phần tùy chỉnh bật tắt trong Data/world/config/ini/Custom.
- Buff và thời gian chờ kỹ năng còn nguyên sau khi thoát game, tiếp tế pháo đài, đổi Echo Crystal, đổi phiếu vũ khí bóng, TvT, Deathmatch, Capture the Flag, người chơi giả. Người chơi giả bật bằng EnableFakePlayers trong Data/world/config/ini/Custom/FakePlayers.ini; ba sự kiện do GM mở bằng //event_start.
- Phần chưa có nằm trong [REMAINING_ISSUES.md](docs/REMAINING_ISSUES.md). Chi tiết ở cuối [báo cáo](docs/IMPLEMENTATION_REPORT.md). Các phần này chưa được xác nhận trên client thật.

## Đợt thế giới chung

- **Quái thường:** mọi quái, boss, rương và lính gác ngoài đồng nằm trong thế giới chung. Mọi người thấy cùng một con, cùng vết thương, cùng xác và một lần rơi đồ. Core, Queen Ant, Orfen và Etis chỉ có một bản. Quái ban ngày và ban đêm thay nhau.
- **Script ngoài đồng:** khoảng 118 script trong Ports/Field phản ứng với quái dùng chung. Bản cũ trong phiên chỉ còn phục vụ quái của quest.
- **Geodata:** tệp `XX_YY.l2j` nằm trong Data/geodata (khoảng 800 MB, không đưa vào git). Sinh lại bằng `python -X utf8 tools/geodata.py <client> <thư mục java của L2J> <bin của JDK 25>`. Có tầm nhìn, tìm đường, vật cản, độ cao, sát thương khi ngã, cửa đóng và các lệnh GM về địa hình.
- **Mặt đất khi không có geodata:** `Data/ground.tsv`, tạo lại bằng `python -X utf8 tools/ground.py <thư mục client>` (cần numpy, chỉ đọc client).
- **Chết và PvP:** mất kinh nghiệm, cờ PvP, karma, rơi đồ, vitality.
- **Phụ bản:** Seven Signs, Jinia, Freya, Kamaloka, Rim Kamaloka, Zaken, Crystal Caverns, Chambers of Delusion, Dark Cloud Mansion, Mithril Mine, Nornil's Garden và ngục lâu đài.
- **Clan hall:** đấu giá, tiền thuê, chức năng, cửa, trang quản lý.
- **Cấu hình:** đọc tệp trong Data/world/config/ini. 1.035 trên 1.106 khóa được mã dùng tới; 71 khóa còn lại được liệt kê trong REMAINING_ISSUES.
- Bộ world-test có 505 bài. Phần chưa có nằm trong [REMAINING_ISSUES.md](docs/REMAINING_ISSUES.md).

## Đợt điều kiện và hiệu ứng kỹ năng

- **Điều kiện:** cả 45 loại điều kiện trong dữ liệu đều được kiểm tra khi dùng kỹ năng. Trước đợt này là 2. GM được bỏ qua, giống Java.
- **Hiệu ứng:** 169 trên 178 tên có mã trong phần kỹ năng. Chín tên còn lại nằm ở đầu bảng của [REMAINING_ISSUES.md](docs/REMAINING_ISSUES.md).
- **Chiến đấu:** đòn đánh có thể trượt, CP đỡ sát thương từ người chơi trước HP, HP, MP và CP hồi theo công thức Java cả khi đang đánh. Thuộc tính dùng công thức Java.
- **Mới có:** cubic, bẫy, tích năng lượng, giả chết, ẩn thân, phản đòn, trộm buff, spoil và sweep, xác quái nằm lại vài giây.
- **Kỹ năng tự kích hoạt:** xét đòn chí mạng, đòn thường hay kỹ năng, và loại vũ khí.
- Bộ world-test có 255 bài.

## Animation kỹ năng (đang chờ xác nhận trên client thật)

Kỹ năng nay đi qua các pha như SkillCaster của Java: gói 72 và thanh niệm 107, gói 84 trước khi thanh niệm đầy 400 ms, tác dụng khi thanh đầy. Đồ của quái rơi ra đất, herb có tác dụng khi nhặt và không vào túi. Máy chủ theo dõi vị trí thật khi nhân vật đang chạy; đặt HF_WALK=1 để integration-host cũng làm vậy. python Tests/Tcp/walk_test.py kiểm tra việc đi lại, đánh và nhặt đồ ở chế độ này. Đặt HF_MOVE_LOG=1 để ghi độ lệch vị trí giữa client và server vào move-log.txt. Bộ world-test có 229 bài.

- Ghi log: đặt biến môi trường HF_SKILL_LOG=1 rồi chạy máy chủ, log nằm ở skill-log.txt trong thư mục đang đứng. Giá trị khác 1 được hiểu là đường dẫn tệp. Mặc định tắt.
- Đo qua TCP trong thư mục tạm: `python Tests/Tcp/skill_timing.py` (cần pycryptodome).

## Đợt hoàn tất gói tin

Cả 271/271 gói tin từ client mà Java có xử lý nay đều có nơi nhận: 157 gói thường và 114 gói mở rộng. Trước đợt này là 187. Một số gói chỉ được đọc rồi bỏ qua, phần lớn vì Java cũng vậy. Con số này không đo mức giống Java.

- **Công thành:** lịch tự động, đăng ký được lưu, trận đánh, tháp, trại, khắc ấn, đổi chủ, chủ thành chọn giờ trận sau.
- **Pet và servitor:** gọi, thức ăn, túi đồ, đổi tên, tiến hóa, cưỡi, chia kinh nghiệm, beast shot.
- **Cường hóa kỹ năng:** thường, an toàn, bỏ cường hóa, đổi nhánh.
- **Tổ đội:** phòng tìm tổ đội, cách chia đồ, đấu tay đôi một và nhiều người.
- **Phương tiện:** tàu, khí cầu công cộng, khí cầu clan.
- **Olympiad:** đăng ký, trận đấu, xem trận, xếp hạng, anh hùng.
- **Bảng cộng đồng, lệnh GM và đơn khiếu nại.**
- **Khác:** bình chọn, điểm săn boss, đấu giá vật phẩm, bản đồ pháo đài, sổ Seven Signs, kỹ năng ném xuống đất và dẫn phép.
- Bộ world-test có 219 bài. Phần chưa có nằm trong [REMAINING_ISSUES.md](docs/REMAINING_ISSUES.md).

Cấp quyền GM cho nhân vật khi máy chủ đang tắt: `dotnet run -c Release --no-build -- gm <nhân vật> <mức>`. Mức 100 là quyền cao nhất. Trong game gõ //admin để mở bảng lệnh.

## Đợt gói tin và vật phẩm

Máy chủ xử lý 187/271 gói tin từ client mà Java có xử lý: 122/157 gói thường và 65/114 gói mở rộng. Trước đợt này là 52. Con số đếm gói có mã xử lý, không đo mức giống Java của từng gói.

- **Vật phẩm:** mặc và tháo đồ, vứt, nhặt, hủy, kết tinh, soulshot, cung và mũi tên, cường hóa, thuộc tính, augment, kho cá nhân, kho clan, kho freight, giao dịch, cửa hàng cá nhân, chế tạo, thư kèm đồ, henna.
- **Clan:** danh sách thành viên, cấp bậc và quyền, huy hiệu, danh hiệu, đuổi, rời, chiến tranh, liên minh, đăng ký công thành.
- **Khác:** chat, chặn, bạn bè, macro, phím tắt, bookmark, xóa và khôi phục nhân vật, trở về màn hình chọn nhân vật.
- Bộ world-test có 119 bài. Phần chưa có nằm trong [REMAINING_ISSUES.md](docs/REMAINING_ISSUES.md).

## Đợt chuyển 71 tệp AI cuối

Đủ 846/846 tệp có mã C# qua build: 547 quest và 299 AI. Không còn tệp chờ hoặc dở. Số này không đo mức tương đương hành vi với Java.

- [Đối chiếu 71 tệp](docs/conversion-71.tsv) ghi trạng thái, phụ thuộc, bài thử và giới hạn của từng tệp. [Báo cáo](docs/IMPLEMENTATION_REPORT.md) mô tả các hệ thống đã thêm. [Vấn đề còn lại](docs/REMAINING_ISSUES.md) ghi phần chưa có.
- 71 script chạy trong một thế giới dùng chung: mọi người chơi thấy cùng NPC, cùng HP boss, cùng phụ bản. Trạng thái boss, Hellbound, lâu đài, pháo đài, manor được lưu và nạp lại sau khi khởi động.
- Chạy bộ thử mới bằng `dotnet run -c Release --no-build -- world-test 0 1`. Tại mốc đó bộ này có 80 bài. Thêm `world-smoke` để chạy cả thế giới 4 giờ mô phỏng và `world-fuzz 0 1` để gọi mọi sự kiện.
- [Log kiểm thử](docs/tests-current.txt) ghi lần chạy cuối.

## Đợt chuyển 79 tệp AI (lịch sử)

8 tệp mới đã qua build Release. Tại mốc đó, 775/846 tệp có mã C# biên dịch được, gồm 228/299 tệp AI và 547/547 tệp thuộc nhóm quest. Máy chủ nạp 543 lớp quest và 215 script NPC. Số tệp qua build không đo mức tương đương hành vi với Java.

- [Đối chiếu 79 tệp](docs/history/conversion-79.tsv) dẫn tới các bản C# trong Ports. 71 tệp còn thiếu khi đó gồm 35 tệp khu vực, 9 tệp boss và 27 tệp khác. Tổng số dòng Java còn lại là 42.334, tính cả chú thích.
- RaidEncounter dùng dữ liệu vùng từ custom_boss.xml, lưu vị trí, HP, MP và hạn hồi sinh của Core, Queen Ant và Orfen. Các phiên vẫn có bản thể boss riêng. Chưa đồng bộ sát thương giữa các phiên và chưa mô phỏng đủ lời nguyền, hỗ trợ đồng minh hay tất cả hành vi của lính.
- BossChecks kiểm tra cổng sau khi hạ Core, nạp lại hạn hồi sinh, ấu trùng và phép hồi máu của kiến, Orfen rút lui, Etis tạo và thu hồi bóng, cùng phụ bản Secret Area. Bóng Etis liên kết trực tiếp với boss đã sinh ra chúng.
- TroopChecks kiểm tra hai tầng Demon Prince và Ranku, điều kiện tổ đội, tiêu hao Seal Breaker, cổng ra và thời gian đóng phụ bản. Đặt lại lượt vào lúc 06 giờ 30 thứ Tư và thứ Bảy theo giờ máy chủ.
- [Log kiểm thử](docs/tests-current.txt) dùng máy chủ Linux và client TCP mô phỏng. Chưa kiểm tra bằng client Windows High Five.

## Đợt trước

- Q511, Q726, Q727 dùng chung đối tượng phụ bản và danh sách thành viên. DungeonChecks khởi tạo phụ bản trực tiếp để thử các đợt quái, phần thưởng, nhánh thất bại và cô lập tổ đội. Chưa đi đủ các bước chiếm thành, đăng ký và vào phụ bản bằng client. Các quái trong cùng phụ bản dùng chung trạng thái. Một số hẹn giờ do phiên người chơi quản lý.
- Q255 dùng hộp thoại gốc khi gặp NPC, sự kiện 31, trình đơn, hẹn giờ và gói hướng dẫn. Đặt HF_DISABLE_TUTORIAL=1 để tắt. Tests/Tcp/gameplay.py đọc nhật ký theo ID và kiểm tra Q1 biến mất sau khi trả quest. Bài thử gốc yêu cầu nhật ký trống nên được chạy thêm khi tắt Q255.
- ClanMaster hỗ trợ hẹn chuyển quyền lúc nạp lại máy chủ, hủy yêu cầu, hẹn giải tán sau 7 ngày, khôi phục và hiển thị danh sách kỹ năng. Mô phỏng mức phạt bằng 4% lượng XP cần cho cấp kế tiếp dưới cấp 85. Chưa có đầy đủ giao dịch mua kỹ năng và hệ thống chiến tranh clan.
- Dữ liệu Hellbound chuyển sang trạng thái chung của máy chủ. Khi chưa có dữ liệu chung, bản ghi cấp cao nhất rồi điểm cao nhất được dùng làm mốc. Tốc độ tăng, giảm điểm mặc định là 1. Có thể chỉnh qua RateHellboundTrustIncrease và RateHellboundTrustDecrease trong Rates.ini. AI ngoài phụ bản vẫn mô phỏng theo phiên.
- Hệ thống vùng giả lập độ cao Tar Beetle bằng trung điểm của giới hạn Z. Sandstorms di chuyển giới hạn quanh điểm sinh. Hiệu ứng chiến đấu, né tránh, đường đi và các cảnh do client phát chưa được kiểm chứng đầy đủ.
- Chạy lại bằng dotnet build -c Release, dotnet run -c Release --no-build -- test, dotnet run -c Release --no-build -- game-test, python Tests/Tcp/integration.py, python Tests/Tcp/gameplay.py và python Tests/Tcp/party_test.py. Các bài TCP cần pycryptodome. Khi sửa mã sinh tự động trong Scripts, sửa quy tắc Python tương ứng để lần chạy tools/convert.py kế tiếp giữ được thay đổi.


## Thay đổi sau v4

Các gói ZIP v4 giữ nguyên. Kiểm tra bản mới bằng lệnh build và test trong thư mục HighFive. Xem docs/coverage.txt và docs/pending.tsv để tra từng tệp, các callback chưa được hỗ trợ và lỗi khi chuyển đổi.

### Từ mốc 127 tệp

Bảng conversion-127.tsv đối chiếu 127 tệp chờ và 5 tệp dở. Đã biên dịch thêm CastleSiegeManager, CastleTeleporter, CastleMercenaryManager, SplendorNinjas và KrateisCube. Còn 113 AI, 9 quest và 5 tệp dở.

CastleChecks đặt trước trạng thái công thành và đăng ký đấu trường trong bộ nhớ. Chưa có lịch công thành tự động hoặc luồng vào Kratei từ client. Điểm cá nhân hiển thị sau khi cộng điểm. Dịch chuyển dùng điểm đích trong XML và không thêm độ lệch ngẫu nhiên. Vé lính đánh thuê dùng hội thoại HTML, giá cơ sở từ XML và mỗi lần mua một vé. Chưa có cửa sổ giao dịch gốc hoặc triển khai lính từ vé.

ClanMaster đã hỗ trợ cấp 6–10, đặt tên học viện, lập Royal Guard và Knight Unit, đổi tên, bổ nhiệm thành viên đang online, phân quyền và lưu thông tin đơn vị. Bài kiểm thử tạo sẵn danh sách thành viên để kiểm tra phí nâng cấp. Chưa hỗ trợ cấp 11 và đầy đủ giao dịch mua kỹ năng.

### Từ mốc 139 tệp

Bảng conversion-139.tsv đối chiếu 139 tệp chờ và 5 tệp dở. Thêm 12 tệp AI và dữ liệu đã biên dịch, còn 118 AI và 9 quest chờ chuyển. Năm tệp dở vẫn cần hoàn thiện. Số tệp bao gồm các lớp hỗ trợ nên khác số script nạp lúc chạy.

BufferChecks kiểm tra 34 cấu hình NPC buff, phạm vi, thời hạn, điều kiện biến hình Divine Beast, đội lính Timak, giới hạn thông báo Altar, Naia, tham số spawn và cửa Hellbound. Vật phẩm 5561 và 20868 đã có luồng triệu hồi. Các vật phẩm có điều kiện vùng, hiệu ứng đặc biệt như xóa nhạc, chỉ số chưa có trong combat, và kiểm tra PvP vẫn chưa đủ. NoRandomActivity đặt cờ hành vi. Máy chủ chưa mô phỏng đầy đủ hoạt ảnh ngẫu nhiên. Kiểm thử Divine Beast tạo sẵn pet.

### Từ mốc 146 tệp

Xem conversion-146.tsv để đối chiếu 146 tệp chờ và 5 tệp dở. Thêm Q655, FeedableBeasts, Epidos, Amaskari, BaseTower, GeneralDilios và biến thể LegacyShadowSummoner. Server mặc định chạy ShadowSummoner cùng ID 25722 để tránh gọi hai script trùng. Biến thể cũ được kiểm thử riêng.

Đặt HF_BEAST_SIEGE_MS bằng thời điểm công thành tính theo mili giây Unix UTC trước khi bật server. NPC 35627 nhận đăng ký trong hai giờ trước mốc này. Chưa có lịch tự lặp. tools/beast_data.py đọc bảng tăng trưởng từ Java khi chạy tools/convert.py. Kiểm thử dùng nhánh thuần hóa thành công đặt trước để kiểm tra trần 10 viên và đổi giấy phép. Chưa kiểm chứng toàn bộ hành vi pet hay hiệu ứng chỉ số phép của Amaskari trên client.

TerritoryWarSuperClass đã thêm thông báo phòng thủ và chia tiến độ tổ đội. Vẫn thiếu một phần xử lý căn cứ, điểm chiến trường và tích hợp PvP.

### Từ mốc 172 tệp

Bảng conversion-172.tsv đối chiếu 172 tệp chờ và 5 tệp dở. Đã biên dịch thêm 8 quest và 25 AI. Còn 9 quest và 130 AI chờ chuyển, 5 tệp dở.

Ở mốc trước, 767/846 tệp đã biên dịch. Đợt trước thêm DrakeLeader, Ballista, DestroyedTumors, Nemo và Maguen. TroopChecks mô phỏng sinh lính, thu hồi lính, mục tiêu bom, hội thoại, nhận máy thu thập, tăng cấp plasma và hết giờ. Chưa kiểm chứng toàn bộ trận công thành, dịch chuyển trong instance hoặc chỉ số buff qua client. Ngưỡng 90% túi đồ dùng 72 ô trên 80, thưởng Ballista mặc định 30 điểm. Cấp plasma chỉ lưu trong phiên.

Q422 dùng bảng kinh nghiệm Sin Eater. Máy chủ chuyển kinh nghiệm hạ quái sang pet đang triệu hồi cùng phiên. Chưa mô phỏng thức ăn và toàn bộ chỉ số pet. Black Judge đọc cấp phạt đã lưu và ước tính cấp trang bị theo cấp nhân vật. TownPets di chuyển theo tọa độ, chưa kiểm tra geodata.

Q456 kiểm tra người đánh boss trong kênh chỉ huy bằng dữ liệu mô phỏng. Q693 kiểm tra bốn mức khó với hai người chơi trong bộ nhớ. Q694 và Q695 kiểm tra trả thưởng với mã thưởng đặt sẵn. Các bài này chưa kiểm tra toàn bộ trận đấu qua client.

### Đợt tiếp theo từ mốc 194 tệp

- Xem conversion-194.tsv để đối chiếu 194 tệp chờ và 13 tệp dở. Thêm 22 tệp chờ và 8 tệp dở đã biên dịch. Còn 172 tệp chờ và 5 tệp dở. Tệp C# viết trực tiếp cho HellboundPointData và TerritoryWarSuperClassLoader nằm trong Ports. Script sinh tự động nằm trong Scripts.
- Q146 kiểm tra điều kiện Q109, hạ Queen Shyeed và nhận thưởng một lần. Q501 dùng quan hệ giữa NPC và rương, có hiệu ứng độc và khóa di chuyển. Chưa thử toàn bộ Q501 với nhiều thành viên clan. Bài đầu Q255 có 7 cặp NPC và 11 nghề. Máy chủ tự nhặt đá và tự nộp thư khi nói chuyện với người hướng dẫn. Các bài hướng dẫn tiếp theo còn thiếu.
- Test AI bao gồm ngưỡng biến hình, đợt quái Shadow Summoner, hồi máu của bọ, giới hạn tăng sức đánh, Ranku và kiểm tra phí dịch chuyển Ketra. FleeMonsters dùng tọa độ đích trực tiếp, chưa kiểm tra vật cản bằng geodata. Sát thương và hiệu ứng theo thời gian dùng công thức đơn giản. Trạng thái giấy phép và hoạt động của phi thuyền do clan lưu, chưa có hệ thống điều khiển phi thuyền.
- tests-current.txt ghi kết quả kiểm thử bản Release trên Linux. Số lớp được nạp khác số tệp nguồn vì có lớp hỗ trợ, lớp chuyển một phần và lớp C# viết riêng.

### Đợt trước

- So với mốc 275 tệp chờ chuyển, 51 tệp quest và 30 tệp AI đã biên dịch. Bốn tệp AI khác chuyển từ một phần sang biên dịch được. Xem conversion-delta.tsv để đối chiếu từng tệp.
- QuestMasterHandler nạp theo danh sách Java rồi bổ sung các lớp quest riêng của bản C#. Bộ kiểm thử báo số lớp thiếu và kiểm tra lỗi khởi tạo.
- Q21 dùng đường đi từ XML. Q610 và Q616 dùng mốc thời gian phía máy chủ. Test Q610 kiểm tra nạp lại và hết hạn. Cửa Pagan Temple có hẹn giờ, chưa kiểm tra va chạm bằng geodata.
- Q551–553 nhận kết quả Olympiad từ máy chủ. Test gọi trực tiếp hàm kết thúc trận, kiểm tra chứng nhận, chuỗi thắng, thua và kết quả trùng. Chưa có hệ thống ghép trận Olympiad hoàn chỉnh.
- Q998 kiểm tra Q141 và khóa lựa chọn sau khi bắt đầu Q142 hoặc Q143. Test thiết lập trước trạng thái Q141, kiểm tra cả hai lựa chọn và thử chọn lần hai.
- Mười vũ khí nhiệm vụ (748, 1142, 1181, 1182, 3026–3029, 3471, 4665) hỗ trợ USE_ITEM và ghi nhận đòn kết liễu vật lý. Một số buff mới chỉ theo dõi thời hạn. Aura Bird lưu hình dạng, chưa có cơ chế bay.
- Seed of Infinity lưu giai đoạn và bộ đếm trong accounts.json.seed. Test mô phỏng hạ Cohemenes và Ekimus, đóng cổng sau 24 giờ và gọi trực tiếp sự kiện phòng thủ. Chưa có đầy đủ các trận phòng thủ hoặc chuyển tự động sang giai đoạn 6.
- Ice Queen’s Castle 137 và Pailaka 43–45 có phiên riêng, đọc vị trí NPC từ XML và đưa người chơi về điểm ra khi hết giờ. Đăng nhập lại sẽ rời phiên. Test gọi trực tiếp script, dùng đồng hồ mô phỏng. Chưa có đầy đủ cửa, đường đi, AI đồng đội, boss và đồng bộ nhóm. Kịch bản Freya dùng thời gian định sẵn.
- Hai file BleedingFly cùng điều khiển NPC 25720. Cả hai được biên dịch riêng, chỉ bản DragonValley được đăng ký để tránh triệu hồi hai lần.
- Clan lưu trong JSON, có tạo clan, nâng cấp đến cấp 5, mời, nhận lời, rời nhóm và cộng danh vọng. Đã có liên minh, học viện và người bảo trợ ở mức cơ bản. Chiến tranh clan có từ đợt gói tin.
- Q708–716 đọc chủ thành và hợp đồng pháo đài từ dữ liệu clan. Test Q710 đặt trước quyền sở hữu, thời gian công thành và bước 9 để kiểm tra kết quả. Chưa thể chiếm thành hay ký hợp đồng qua client. Chưa có lịch công thành tự động.
- Seven Signs dùng chu kỳ 14 ngày theo giờ máy chủ, tính từ 18h ngày 01/01/2024. Có đăng ký phe, nộp đá, tính điểm đơn giản và kiểm soát cửa hầm. Chưa có Festival và kế thừa quyền giữ ấn từ chu kỳ trước.
- Script nhận thêm sự kiện khi người chơi vào tầm nhìn hoặc tầm phát hiện, khi NPC dùng xong kỹ năng và khi quan sát một số phép chiến đấu. Chưa bao phủ mọi kỹ năng hoặc sinh vật.
- Tạo và hủy NPC theo phiên, hẹn giờ theo NPC, đánh và hạ quái. Các NPC tạm và bộ hẹn giờ không lưu qua lần đăng nhập sau.
- 34 Saga dùng chung lớp xử lý. Test đặt trực tiếp một số giai đoạn để kiểm tra nhận quest, triệu hồi, hết giờ, giết quái và đổi nghề. Đã thử chia dấu ấn theo phạm vi tổ đội và trường hợp người ngoài dùng kỹ năng lên chủ nhiệm vụ hoặc Archon. Đã sửa nghề trước của Elemental Master thành Elemental Summoner theo PlayerClass.java và Q92.
- Hellbound cập nhật cấp theo chu kỳ 60 giây, cấp 4 yêu cầu hạ Derek. Dữ liệu có 598 vị trí và bốn cửa theo cấp.
- Territory War có 19 bộ quy tắc, lịch dự kiến, tiến độ Q147, Q148, Q176 và 81 vị trí cờ. Đã thử xử lý sự kiện bằng mô phỏng. Chưa có toàn bộ luồng đăng ký, PvP và đồng bộ chiến trường qua client.
- Party qua TCP hỗ trợ mời, phản hồi, rời nhóm và loại thành viên. Có kiểm tra khoảng cách và instance cho một số quest. Mỗi kết nối vẫn có bộ NPC riêng. Chưa có chia đồ theo chế độ, chia EXP, đồng bộ toàn bộ chỉ số nhóm cho mọi thành viên. Kênh chỉ huy đã hỗ trợ mời, nhận và loại nhóm.

## Chơi thử đoạn hướng dẫn với client 3D riêng

Giải nén HighFive-v4-win64.zip. Cài Python 3 và chạy `py -3 -m pip install pycryptodome` một lần nếu chưa có thư viện này. Mở **05-PlayDemo.cmd**. Không cần mở thêm server. Demo tự tạo tài khoản tạm, dùng cổng loopback tự chọn và mở trình duyệt với WebGL. Nếu trình duyệt không tự mở, dùng URL in trên terminal. Đóng terminal để kết thúc. Dữ liệu demo được tạo riêng cho mỗi lần chạy.

- **E** nói chuyện với Newbie Helper để nhận nhiệm vụ. **Esc** đóng hộp thoại.
- **F** tự đánh Gremlin gần nhất trong tầm. Di chuyển bằng **W A S D**, kéo chuột để xoay camera. Nếu đứng quá xa, lại gần rồi bấm F.
- Sau khi nhặt Blue Gemstone, bấm **E** cạnh Newbie Helper nhận thư và 200 Soulshot. Bấm **R** cạnh Roien nhận 200 viên nữa.

Tên nhân vật, tọa độ, HP, sát thương và đồ nhận được lấy qua TCP. Địa hình và mô hình do client thử nghiệm tự vẽ. Demo chỉ hiển thị Hero0, Roien, Newbie Helper và Gremlin. Client này chưa hỗ trợ toàn bộ các cửa sổ, địa điểm và lớp nhân vật. Mã kết nối thử nghiệm dùng Python. Phần xử lý server và nhiệm vụ dùng C#.

## Phạm vi mã tại workspace

- v4 thêm 15 script đổi nghề. Mã nghề lưu trong JSON, chỉ số, trang bị và kỹ năng vẫn dựa trên nghề khởi đầu. NPC dịch chuyển dùng tọa độ cố định, chưa xử lý độ lệch ngẫu nhiên. Test Artisan kiểm tra nạp lại JSON. 10.227 lượt gọi onKill với trạng thái giả lập 1–3 kiểm tra lỗi thực thi, chưa xác minh từng phần thưởng.
- 10.462 mẫu NPC. 44.226 vị trí khi khởi tạo, trong đó có 3.982 quái đi theo. Đã xét 479 nhóm có hiệu lực, bỏ qua nhóm tắt sẵn và FakePlayers. Mỗi phiên có môi trường riêng. Vị trí trong đa giác được lấy mẫu, độ cao dùng trung điểm giới hạn XML. Chưa có geodata và đồng bộ nhiều người chơi.
- AI hỗ trợ đuổi, đánh trả, rút lui, hồi sinh, gọi đồng đội và một số hành vi riêng theo ID. 299/299 tệp nhóm AI đã biên dịch. Có 37 quy tắc biến hình khi bị đánh, 5 khi chết và 31 loại berserker. Boss và phụ bản của 71 tệp cuối chạy trong thế giới dùng chung.
- Combat có đòn vật lý, chí mạng, Wind Strike, Spoil và Self Heal, HP/MP, EXP, SP, lên cấp và tự nhặt một phần bảng rơi. Chỉ số và các hiệu ứng còn đơn giản hóa. Chưa đủ kỹ năng, trang bị, PvP, cửa hàng, party và clan. Sát thương chưa đối chiếu toàn bộ với Java.
- 547/547 tệp trong nhóm quest đã có mã C# biên dịch được. Một số nhiệm vụ còn phụ thuộc AI và các hệ thống máy chủ chưa đầy đủ.
- Mở **04-GameplayTests.cmd** chạy kiểm tra logic không cần Python. Bộ kiểm tra thực hiện 34.474 lượt gọi hội thoại ban đầu trên 11 lớp nhân vật, thử ngưỡng biến hình, hồi sinh bằng đồng hồ mô phỏng, tutorial, Bring Wolf Pelts và Orc Hunting. Chạy `py -3 Tests/Tcp/gameplay.py` để đi qua Letters of Love trên TCP bằng dữ liệu tạm. Chạy `py -3 Tests/Tcp/integration.py` để kiểm tra đăng nhập. Các bài test không đánh giá tất cả nhiệm vụ đến cuối.

## Chạy server riêng với tài khoản lưu lâu dài

1. Giải nén toàn bộ HighFive-v4-win64.zip vào thư mục riêng. Giữ XML, DLL và EXE cùng cấu trúc. Bản này kèm .NET, không cần Java hoặc MySQL.
2. Chạy **01-CreateAccount.cmd**. Nhập tên gồm 3–14 chữ cái ASCII, số hoặc dấu gạch dưới. Mật khẩu thử nghiệm gồm 8–16 ký tự ASCII in được, không có khoảng trắng. Khi nhập mật khẩu, cửa sổ không hiện ký tự. Chỉ dùng mật khẩu riêng cho bản thử.
3. Chạy **02-StartServer.cmd** và giữ cửa sổ mở. Hai dịch vụ cùng tiến trình lắng nghe 127.0.0.1 trên cổng 2106 và 7777. Nếu cổng bận, dừng tiến trình đang dùng cổng rồi thử lại.
4. Khi có client High Five hợp lệ hỗ trợ cấu hình máy chủ riêng, đặt máy chủ đăng nhập là 127.0.0.1 và cổng 2106 trên cùng máy. Các revision hỗ trợ là 267, 268, 271 và 273. Đăng nhập bằng tài khoản vừa tạo, chọn server số 1, tạo nhân vật rồi chọn vào game. Gói tải xuống không có client, bản đồ hay tài nguyên đồ họa.
5. Khi nhận EnterWorld và gửi xong các gói khởi tạo, console in tên nhân vật và revision. Dòng này xác nhận trạng thái phía server. Cần xem trực tiếp cửa sổ client để biết thế giới đã hiển thị hay chưa.
6. Dùng Ctrl+C để dừng. Dừng server trước khi tạo thêm tài khoản hoặc đổi mật khẩu. Quên mật khẩu thì chạy `HighFive.exe password <tên tài khoản>` (hoặc mục 4 trong menu) và gõ mật khẩu mới hai lần. Lệnh giữ nguyên nhân vật và để lại một bản sao `accounts.json.<thời gian>.bak`. Có thể mở HighFive.exe và dùng menu thay cho các tệp cmd.

Dữ liệu ở %LOCALAPPDATA%\MobiusHighFiveLocal\accounts.json. Tài khoản dùng salt ngẫu nhiên và PBKDF2-SHA256. Sao lưu khi server đã dừng. Không chia sẻ tệp này. Phiên chơi dùng vé một lần hết hạn sau 90 giây. Dịch vụ chỉ dành cho localhost, giữ PacketEncryption=False của GameServer gốc. Giao thức đăng nhập dùng thuật toán cũ để tương thích. Không đưa dịch vụ ra Internet.

## Build từ source

Cài .NET SDK 8 và mở HighFive.sln bằng Visual Studio 2022 17.8 trở lên hoặc dùng các lệnh sau trong thư mục HighFive.

```
dotnet build HighFive.sln -c Release
dotnet run -c Release --no-build -- account ten_test
dotnet run -c Release --no-build -- password ten_test
dotnet run -c Release --no-build -- serve
```

Gói BouncyCastle.Cryptography 2.6.2 nằm trong packages. Không cần Python để build hoặc chạy server. Muốn tự tạo bản Windows kèm runtime, dùng SDK có quyền tải runtime pack phù hợp.

```
dotnet publish HighFive.csproj -r win-x64 -c Release --self-contained true --source ./packages --source https://api.nuget.org/v3/index.json
```

## Kiểm tra

```
dotnet run -c Release --no-build -- test
python -m pip install pycryptodome
python Tests/Tcp/integration.py
python Tests/Tcp/gameplay.py
python Tests/Tcp/party_test.py
dotnet run -c Release --no-build -- game-test
dotnet run -c Release --no-build -- world-test 0 1
```

Bộ test .NET thực hiện 9.959 phép kiểm tra, phần lớn là tra cứu mã thông báo. Bộ Python dùng cổng loopback ngẫu nhiên và thư mục tạm riêng, cần chạy sau khi build Release. Nó dùng triển khai giao thức riêng để kiểm tra đăng nhập với hai định dạng RSA, từ chối mật khẩu sai và revision lạ, kiểm tra vé dùng lại, thứ tự trạng thái, tên trùng, giới hạn 7 nhân vật, 11 lớp khởi đầu qua hai bộ dữ liệu, 4 revision, thông tin nhân vật, phím tắt, di chuyển và nạp lại vị trí sau khởi động lại. Kết quả này chưa xác nhận tương thích với client chính thức.

## Phạm vi mã nguồn

- Network/Wire.cs xử lý khung TCP, LoginEncryption, NewCrypt và ScrambledKeyPair. Network/Server.cs quản lý các phiên login và game. Session/Realm.cs lưu tài khoản, nhân vật và vé. Network/WorldPackets.cs dựng các gói chọn nhân vật và khởi tạo thế giới.
- Session/PlayerData.cs đọc bảng EXP, mất EXP, karma, lớp và trang bị. Thư mục StartingClass và Skills chứa XML cho 11 lớp. Chạy `dotnet run -c Release -- 0 68` để xem ví dụ Human Fighter cấp 2.
- Network/Protocol.g.cs chứa enum, điều kiện trạng thái, 217 bộ đọc và 139 bộ ghi đơn giản. Hai JSON chứa mã và chuỗi gốc. Có thể tạo lại phần sinh tự động bằng `python tools/generate.py <thư-mục-gốc-chứa-java-và-dist>`. Các bộ đọc/ghi này chưa được nối toàn bộ vào luồng xử lý server.
Với mã nguồn, build trong thư mục HighFive. Dùng `dotnet run -c Release --no-build -- game-test`, `python Tests/Tcp/gameplay.py` hoặc `python ../Viewer/play.py`. Dùng Python 3.10 trở lên và pycryptodome. Gói source đã có file C# sinh sẵn. Công cụ tools/convert.py chỉ dành cho người phát triển muốn tái tạo phần quest trên bản sao mã nguồn. Nó tạo lại Scripts/*.cs và gọi trình biên dịch, giữ các tệp biên dịch được. tools/ai_data.py trích bảng quy tắc từ cây dữ liệu Java. Cả hai nhận đường dẫn dist/game/data từ dự án gốc. Giữ giấy phép trong LICENSE và Viewer/THREE-LICENSE.

### Đối chiếu đợt 122 tệp

conversion-122.tsv theo dõi 122 tệp chờ và 5 tệp chuyển dở. Có thêm 6 quest và 10 AI biên dịch được. docs/conversion-blockers.tsv ghi lý do cho từng tệp còn lại, gồm hai package-info.java chỉ chứa thông tin gói. Bộ kiểm tra nạp 540 quest và 188 script NPC, gọi 34.474 hội thoại khởi đầu. Xem tests-current.txt để biết các kịch bản đã thử bằng mô phỏng và TCP. Chưa thử với client Windows.

- Q350 đọc LevelUpCrystalData.xml. QuestArenaChecks thử chọn màu, ngưỡng HP và khoảng cách tổ đội. Q421 dùng bảng XP của sáu loại rồng, chia tạm 50% XP cho rồng. Dữ liệu gắn với loại vật phẩm vì kho đang gộp theo ID. Chỉ cho triệu hồi khi có một vật phẩm loại đó. Đánh cây khi có rồng ở bước 2 tự kích hoạt lượt đánh của rồng.
- Q504 đọc HF_BANDIT_REGISTRATION_UNIX và HF_BANDIT_SIEGE_UNIX. Q10275 dùng cách tính sát thương giản lược. Q230 chưa có đầy đủ điều khiển thú chiến đấu. Tàu bay mô phỏng hành trình theo giờ và nhiên liệu, chưa xác minh chuyển động trên client.
