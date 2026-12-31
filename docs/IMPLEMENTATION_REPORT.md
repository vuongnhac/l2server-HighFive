# Báo cáo chuyển đổi 71 tệp AI cuối

Ngày 30/12/2026. Nguồn: L2J Mobius CT 2.6 High Five. Đích: C# / .NET 8.

## Kết quả

| | Java | C# qua build | Chờ | Dở |
|---|---:|---:|---:|---:|
| Quest | 547 | 547 | 0 | 0 |
| AI | 299 | 299 | 0 | 0 |
| Tổng | 846 | 846 | 0 | 0 |

71 tệp của đợt này gồm 35 khu vực, 9 boss và 27 tệp khác, tổng 42.334 dòng Java.

| Mức | Số tệp | Nghĩa |
|---|---:|---|
| COMPILED | 71 | Qua build Release, 0 lỗi, 0 cảnh báo |
| IMPLEMENTED | 71 | Logic Java đã có trong C#, script được đăng ký và nhận sự kiện khi chạy |
| VERIFIED (tự động) | 71 | Có ít nhất một bài thử hành vi đạt |
| Kiểm chứng với client High Five có đồ họa | 0 | Chưa làm |

VERIFIED ở đây chỉ gồm các nhánh ghi trong cột TestCases của [conversion-71.tsv](conversion-71.tsv). Không phải mọi nhánh của mọi script đều có bài thử. Phần chưa có nằm trong [REMAINING_ISSUES.md](REMAINING_ISSUES.md).

## Cách tổ chức

Mã cũ cho mỗi người chơi một bộ NPC riêng (Session/Adventure.cs). Boss và phụ bản của 71 tệp này cần nhiều người cùng thấy một đối tượng, nên chúng chạy trong một thế giới dùng chung:

- **World/**: phần lõi, 50 tệp, 14.740 dòng.
- **Ports/**: 71 script, thêm DestroyedTumors vì nó dùng chung phụ bản với nhóm Seed of Infinity.
- **WorldSession.cs**: nối phiên của người chơi với thế giới chung.
- **world_port.py** và **tools/java_port.py**: danh sách tệp, chép HTML và dữ liệu. tools/convert.py gọi phần này, nên chạy lại không làm mất mã trong Ports.

Script kiểu mới không giữ trạng thái trong biến static. Trạng thái của một lượt phụ bản nằm trong chính phụ bản đó.

## Hệ thống đã thêm

| Nhóm | Nội dung | Tệp chính |
|---|---|---|
| Sự kiện AI | Sinh, chết, bị đánh, thấy sinh vật, phe gọi giúp, dùng xong kỹ năng, thấy kỹ năng, vào/ra vùng, tới điểm đường đi, hẹn giờ, hội thoại | World/Events.cs, World/WorldScript.cs |
| NPC | Ý định AI, hận thù, chọn mục tiêu, quái đi theo, đường đi, hồi sinh, nhóm spawn | World/AI.cs, World/Npc.cs, World/Spawns.cs |
| Boss | Trạng thái, HP, vị trí, hạn hồi sinh, lưu và nạp lại | World/Bosses.cs |
| Phụ bản | Tạo từ XML, thời hạn, quay lại, thời gian chờ, cửa, đưa người chơi ra | World/Instances.cs, World/Doors.cs |
| Kỹ năng | Hiệu ứng, buff, debuff, tỷ lệ trúng, phạm vi | World/Skills.cs |
| Vùng | Sát thương, hiệu ứng, cấm đánh, vùng công thành, vùng boss | World/Zones.cs |
| Lâu đài, pháo đài | Chủ sở hữu, thuế, kho bạc, chức năng, lịch và diễn biến trận | World/Castles.cs |
| Manor | Hạt giống, thu mua, chu kỳ | World/Manor.cs |
| Nghề và kỹ năng | Đổi nghề, nghề phụ, chứng nhận, học kỹ năng, bảng cửa hàng | World/SkillTrees.cs, World/Progress.cs, World/Items.cs |
| Sự kiện | Aerial Cleft, Handy's Block Checker, Fantasy Isle | World/Engines/ |

## Lỗi do kiểm thử tìm ra và đã sửa

- Boss đuổi theo người chơi đã chạy rất xa. Nay hận thù bị bỏ khi mục tiêu ra khỏi các vùng lân cận, như Java.
- Lính công thành không bao giờ đánh trước. Tầm phát hiện của chúng bị đọc thành 0.
- Người quản lý trận pháo đài không xuất hiện. Nay có mặt ngoài giờ trận, rời đi 10 phút trước trận và trở lại sau 180 phút.
- Venom không được sinh ra, và lính lâu đài bị gán nhầm cho pháo đài. Cả hai có sẵn trong Java.
- Trò chơi Monastery thiếu các lò lửa vì không script nào khai báo cần chúng.

## Bài thử đã chỉnh lại

Tôi chạy lặp toàn bộ bộ thử để tìm bài lúc đạt lúc trượt. Các bài sau bị sửa vì giả định sai, không phải để che lỗi:

| Bài | Vấn đề cũ |
|---|---|
| DarkWaterDragon | Đếm nhầm đồ rơi của con rồng thành quà của Fafurion |
| ClassMaster | Ghi tạm vào tệp cấu hình mà bài khác đang đọc |
| UrbanArea | Phụ bản hết 30 phút trước khi sự kiện 2,5% kịp xảy ra |
| PrimevalIsle | Chờ 60 giây cho một phép có tỷ lệ trúng thấp |
| Knoriks, MonasteryOfSilence, TowerOfNaia | Phụ thuộc vị trí hoặc thời điểm ngẫu nhiên |

Trong bộ thử cũ, một phép kiểm tra hộp thoại DestroyedTumors ở Tests/TroopChecks.cs đã chuyển sang bộ mới, vì script này rời khỏi phiên riêng. Không bỏ phép kiểm tra nào khác.

## Kết quả lần chạy cuối

Chạy lại tools/convert.py, build, rồi chạy các bộ thử sau trên Windows 11, SDK 11.0.101, runtime .NET 8.0.34. Log đầy đủ ở [tests-current.txt](tests-current.txt).

| Bộ thử | Kết quả |
|---|---|
| Build Release | 0 lỗi, 0 cảnh báo |
| test | 9.959 phép kiểm tra đạt |
| game-test | Đạt |
| Tests/Tcp/integration.py, Tests/Tcp/gameplay.py, Tests/Tcp/party_test.py | Đạt |
| world-smoke: cả thế giới, 4 giờ mô phỏng | 73 script, 0 lỗi |
| world-test: hành vi | 219/219 bài đạt, 3 lượt liên tiếp |
| world-fuzz: gọi mọi sự kiện | 12.678 lượt gọi, 6/6 phần đạt. 14 lượt ném lỗi do sự kiện đặt sai bối cảnh, nằm trong danh sách cho phép |

## Đợt gói tin và vật phẩm

| Mức | Gói tin | Nghĩa |
|---|---:|---|
| Java có xử lý | 271 | 157 gói thường, 114 gói mở rộng |
| Có mã xử lý trong C# | 187 | 122 gói thường, 65 gói mở rộng |
| Kiểm chứng với client High Five có đồ họa | 0 | Chưa làm |

Bài thử tự động gửi gói thật vào phiên và đọc gói trả về. 39 bài mới gồm 26 bài về vật phẩm và xã hội, 13 bài về clan, liên minh, công thành và kênh chỉ huy. Sáu bài gửi yêu cầu ngẫu nhiên, tổng 36.000 bước: không phiên nào lỗi, không món đồ nào bị nhân đôi, không adena nào tự sinh ra, và trạng thái clan luôn nhất quán. Không phải mọi gói đều có bài thử riêng.

Hai chỗ phải sửa ngoài phần gói tin:

- Người bán hàng, thủ kho, người dịch chuyển và huấn luyện viên trước đây không có trong thế giới chung, nên cửa sổ của họ không mở được. Nay đã có.
- Bài "two connected characters fight one boss" trượt khoảng 1/3 số lượt từ trước đợt clan. Lính theo hầu hồi máu cho boss trước đòn kết liễu, đúng như game. Bài thử nay giữ nhân vật sống và giữ boss ở 1 HP tới đòn cuối. Sau khi sửa, bài đạt 48/48 lượt.

## Đợt hoàn tất gói tin

| Mức | Gói tin |
|---|---:|
| Có nơi nhận trong C# | 271/271 |
| Trong đó chỉ đọc, ghi log hoặc từ chối | Xem bảng ở [REMAINING_ISSUES.md](REMAINING_ISSUES.md) |
| Kiểm chứng với client High Five có đồ họa | 0 |

Đợt này thêm 100 bài thử. Một nhóm bài gọi mọi lệnh GM với 10 bộ tham số và 3 loại mục tiêu.

Lỗi có sẵn được tìm ra và sửa:

- Giới hạn số mục tiêu của kỹ năng diện rộng chưa từng có tác dụng, vì dữ liệu dùng dấu gạch ngang còn mã tách theo dấu chấm phẩy.
- Cửa sổ thông tin công thành bị giữ lại, chỉ mở khi có thay đổi khác của nhân vật.
- Kỹ năng clan không tắt và bật khi danh vọng đi qua 0.
- Bán kính rất lớn trong lệnh GM làm máy chủ đứng.

Một thay đổi ở bài thử cũ: Tests/Tcp/integration.py nay bỏ qua hai gói có thể tới bất cứ lúc nào sau khi vào game. Đó là ExVoteSystemInfo, Java cũng gửi khi vào game, và lời gọi tới Olympiad vào buổi tối.

## Đợt điều kiện và hiệu ứng kỹ năng

| Phần | Trước | Sau |
|---|---:|---:|
| Loại điều kiện được kiểm tra | 2/45 | 45/45 |
| Tên hiệu ứng có mã trong phần kỹ năng | 93/178 | 169/178 |
| Kỹ năng học được còn thiếu tác dụng | 176/1.173 | 5/1.173 |
| Kiểm chứng với client High Five có đồ họa | 0 | 0 |

Kết quả chạy: world-test 255 bài, world-smoke 4 giờ mô phỏng, world-fuzz 6 phần, test, game-test, Tests/Tcp/integration.py, Tests/Tcp/gameplay.py, Tests/Tcp/party_test.py và Tests/Tcp/skill_timing.py đều đạt.

Lỗi có sẵn được tìm ra và sửa:

- Hiệu ứng dành cho lúc kết thúc chạy ngay khi dùng kỹ năng.
- Hiệu ứng dành cho người dùng lại rơi vào mục tiêu.
- Kỹ năng tự kích hoạt theo đòn chí mạng không bao giờ xảy ra, và loại vũ khí không được xét.
- Cửa sổ đấu giá hiện +0 cho các vũ khí mặc định là +15.

Thay đổi ở bài thử cũ:

- Bài "shared skills" và Tests/Tcp/skill_timing.py cho nhân vật cầm chùy, vì Stun Attack nay đòi vũ khí cùn như Java.
- Bài đấu tay đôi chấp nhận HP hồi tối đa 5 %, vì nhân vật nay hồi phục cả khi đang đánh.

## Đợt thế giới chung (31/12/2026)

| Phần | COMPILED | IMPLEMENTED | Kiểm thử tự động | Client thật |
|---|---|---|---|---|
| Mất kinh nghiệm, PvP, karma, vitality | Có | Có, trừ phần ghi ở REMAINING_ISSUES.md | Đạt | Chưa |
| 27 phụ bản trong Ports | Có | Có | Đạt ở các nhánh chính | Chưa |
| Clan hall | Có | Có, trừ trận đánh giành hall | Đạt | Chưa |
| Cấu hình .ini | Có | Khoảng 400/1.097 khóa | Đạt | Không áp dụng |
| Geodata | Có | Có, trừ tệp pathnode | Đạt trên địa hình tự tạo | Chưa |
| Quái và khoảng 118 script ngoài đồng | Có | Có | Đạt với một số script tiêu biểu, phần còn lại chỉ qua fuzz | Chưa |

Kết quả chạy: world-test 337 bài, test, game-test, world-smoke 4 giờ mô phỏng, Tests/Tcp/integration.py, Tests/Tcp/gameplay.py và Tests/Tcp/party_test.py đều đạt. world-fuzz còn hai lỗi null, giống mã Java (Katenar và Ranku). Chạy tools/convert.py trên một bản sao cho ra đúng các tệp Scripts hiện có.

Lỗi có sẵn được tìm ra và sửa:

- Thời gian chờ vào lại phụ bản đọc mili giây thành phút. Crystal Caverns và ngục lâu đài vì thế khóa vĩnh viễn sau một lần vào.
- Dịch chuyển tới tọa độ sát giới hạn số nguyên có thể làm máy chủ đứng.
- Script của phiên và của thế giới chung cùng chạy cho một con quái.
- Độ chính xác của NPC trên cấp 77, né của NPC từ cấp 70, độ chính xác và né của pet tính sai.
- Vùng clan hall tranh đoạt không được nhận ra. Rim Kamaloka chọn sai nhóm quái.

Thay đổi ở bài thử cũ:

- Tests/Tcp/integration.py bỏ qua gói la bàn, hai tin nhắn của Mother Tree và tin nhắn 3108.
- Tests/Tcp/gameplay.py chờ mức kinh nghiệm mới, vì vitality nay cộng thêm kinh nghiệm.
- Hồi sinh trong bộ thử trả 65 % HP, theo cấu hình gốc.
- Bài đánh khi đang niệm phép niệm lại nếu đòn của quái làm đứt phép. Việc đứt phép là ngẫu nhiên và làm bài này thỉnh thoảng trượt.
- Bài pet, spoil, gmspeed, haste, đồ nội thất clan hall và cách đi lại trong bài thử phiên được chỉnh theo hành vi mới.

## Chạy lại

```sh
python -X utf8 tools/convert.py ../scratch/root/dist/game/data
dotnet build -c Release
dotnet run -c Release --no-build -- test
dotnet run -c Release --no-build -- game-test
dotnet run -c Release --no-build -- world-smoke
dotnet run -c Release --no-build -- world-test 0 1
dotnet run -c Release --no-build -- world-fuzz 0 1
python Tests/Tcp/integration.py
python Tests/Tcp/gameplay.py
python Tests/Tcp/party_test.py
```

Ba bài Python cần gói pycryptodome.
