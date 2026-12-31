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

Kết quả chạy: world-test 340 bài, test, game-test, world-smoke 4 giờ mô phỏng, Tests/Tcp/integration.py, Tests/Tcp/gameplay.py và Tests/Tcp/party_test.py đều đạt. world-fuzz còn hai lỗi null, giống mã Java (Katenar và Ranku). Chạy tools/convert.py trên một bản sao cho ra đúng các tệp Scripts hiện có.

Lỗi có sẵn được tìm ra và sửa:

- Thời gian chờ vào lại phụ bản đọc mili giây thành phút. Crystal Caverns và ngục lâu đài vì thế khóa vĩnh viễn sau một lần vào.
- Dịch chuyển tới tọa độ sát giới hạn số nguyên có thể làm máy chủ đứng.
- Script của phiên và của thế giới chung cùng chạy cho một con quái.
- Tin quái chết tới quest và script trễ 5 giây.
- Chạy tới vật phẩm dùng gói dành cho nhân vật, nên client đứng yên mà vẫn nhặt được đồ.
- Lên cấp không có hiệu ứng, không có thông báo và không hồi đầy CP.
- Độ chính xác của NPC trên cấp 77, né của NPC từ cấp 70, độ chính xác và né của pet tính sai.
- Vùng clan hall tranh đoạt không được nhận ra. Rim Kamaloka chọn sai nhóm quái.

Thay đổi ở bài thử cũ:

- Tests/Tcp/integration.py bỏ qua gói la bàn, hai tin nhắn của Mother Tree và tin nhắn 3108.
- Tests/Tcp/gameplay.py chờ mức kinh nghiệm mới, vì vitality nay cộng thêm kinh nghiệm.
- Hồi sinh trong bộ thử trả 65 % HP, theo cấu hình gốc.
- Bài đánh khi đang niệm phép niệm lại nếu đòn của quái làm đứt phép. Việc đứt phép là ngẫu nhiên và làm bài này thỉnh thoảng trượt.
- Bài pet, spoil, gmspeed, haste, đồ nội thất clan hall và cách đi lại trong bài thử phiên được chỉnh theo hành vi mới.

## Cửa sổ túi đồ (31/12/2026)

- Trước đây mỗi thay đổi gửi lại cả ItemList (17), client xếp lại cửa sổ từ đầu. Nay `Adventure.TellItems` chỉ gửi InventoryUpdate (33) cho món thêm, đổi hoặc mất, như Java. ItemList chỉ gửi lúc vào game và khi client hỏi.
- `ItemStack.Place` giữ số ô client gửi qua RequestSaveInventoryOrder, lưu cùng nhân vật và gửi lại trong ItemList. Bản cũ chỉ giữ thứ tự và luôn gửi ô 0.
- Bài thử đã chỉnh: `Tests/Tcp/gameplay.py` tự dựng túi từ gói 33 rồi so với ItemList thay vì chờ gói 17 sau mỗi bước; bài đếm gói trong `WorldPortCasts.cs` chờ gói 33. Bài mới: `ItemWindow`.
- `ItemShots: blessed spiritshots` có thể trượt ngẫu nhiên khi quái kháng phép (sát thương về 1).

## Hiệu ứng soulshot khi đánh (31/12/2026)

- Trước đây shot mới được nạp ngay sau gói Attack, nên MagicSkillUse của shot rơi vào giữa cú vung và client chỉ hiện khi trận đánh dừng (quái chết). Nay `Shots.Ready` nạp trước cú đánh hoặc skill, `Shots.ReadyAfter` nạp lại khi cú vung xong, như `Creature.doAutoAttack` và `onAttackFinish` của Java. Áp dụng cho người chơi, pet, quái chung và quái của phiên.
- Đòn hụt không còn tốn soulshot, như Java.
- Bài mới trong `ItemShots`; bài cũ về soulshot chờ hết cú vung rồi mới kiểm tra nạp lại. Chưa xác nhận trên client thật.

## Thời điểm trúng đòn, Shift+click, tầm nhìn và mặt đất (31/12/2026)

- **Trúng đòn.** `Combat.HitTimes` theo calculateTimeToHit của Java: một tay 0,644, hai tay 0,735, cung và nỏ 0,95 của cú vung; vũ khí đôi trúng hai lần (0,2726 và 0,6), mỗi lần nửa sát thương. Trước đây mọi đòn trúng ở 0,5 nên quái chết trước khi shot hiện. Chu kỳ cung/nỏ là số lớn hơn giữa cú vung và thời gian nạp, không cộng hai số.
- **Tên bay và tốc đánh cao.** Công thức Java chỉ là tỉ lệ của cú vung, nên đánh càng nhanh, quái càng chết sớm trước khi tên tới. `Combat.HitTimes` nay không trừ máu trước lúc client cho thấy: thời điểm AnimNotify_AttackShot trong animation của client, cộng thời gian tên bay (NArrow/Nbolt: 1.500, tăng 3.000 mỗi giây) và 120 ms. Cố ý muộn hơn Java khi tốc đánh cao hoặc bắn xa. Tốc độ bắn không đổi.
- **Shift+click.** `World/NpcView.cs` mở npcinfo.htm (nút Kill, Delete) và các trang NpcView. GM luôn dùng được; người chơi thường cần `AltGameViewNpc` trong NPC.ini và chỉ xem. Biểu tượng lấy từ `Data/icons.tsv`, sinh bằng tools/icons.py. NPC dùng kháng nguyên tố trong mẫu khi tính sát thương.
- **Tầm nhìn.** Như Java: ô hiện tại và tám ô quanh (mỗi ô 2.048), gửi ngay khi sang ô mới. Không nhỏ hơn 2.600 như trước. Sau dịch chuyển, mọi thứ quanh nhân vật được gửi lại khi client báo APPEARING.
- **Mặt đất.** `Data/ground.tsv` có 4.650 vùng, 205.432 điểm và sàn của 3.766 vị trí cố định, sinh bằng tools/ground.py từ bản đồ client (chỉ đọc). Trước đây, thiếu geodata thì quái đứng ở đáy vùng sinh, khoảng một nửa chìm hơn 100 đơn vị. Quái đi dạo cũng đi giữa các điểm này. Đây là khác biệt có chủ ý so với Java; ô có tệp `.l2j` vẫn dùng geodata.
- **Độ cao theo cỡ thân.** Client coi tọa độ z là giữa thân, nên một đơn vị phải ở trên sàn đúng bằng `collision height` của nó. Bằng chứng: vị trí cố định trong nhà của dữ liệu gốc (cao 15 → 15, 27 → 27, 36 → 36, 66 → 66 trên sàn) và ảnh chụp client (Hirokai, Cursed Seer chìm khi cộng 27 cho mọi loài). `Ground.Height` nâng mọi NPC cố định bị chìm (859 vị trí). Quái và boss đặt lơ lửng thì hạ xuống sàn như geodata của Java (714 vị trí, tính cả loài bay và chỗ dưới nước là những trường hợp được giữ nguyên); NPC thường thì giữ. Quái đuổi theo và lính đi kèm cũng tính theo cỡ thân (`Creature.Beside`). Khác Java có chủ ý.
- **Rơi khỏi bản đồ.** Client rơi xuyên đất quá 2.500 đơn vị thì server đưa về chỗ đứng vững cuối cùng (`Rescued` trong Steps.cs, thử trong walk_test.py). Nguyên nhân có khả năng nhất: người chơi chạy nhanh (GM speed), server tính độ cao theo đường thẳng nên ở dưới mặt đất tới 488 đơn vị trên đoạn 168982,-86455 → 162843,-82592. Nay `World/Land.cs` dùng `Data/terrain.gz` (195 bản đồ, sinh bằng tools/ground.py) để người và quái đi theo địa hình ngoài trời; nhà, cầu, hang không có trong đó. Khoảng lệch được chấp nhận tăng theo tốc độ.
- **Tên quest trong hội thoại** bỏ số và tách từ (`Quest.Title`).
- **Giới hạn.** 26 vùng không có điểm (chủ yếu Gracia), hai bản đồ 13_23 và 12_24 không đọc được. Bảy bản đồ khác không có độ cao mặt đất.
- **Bài thử.** Mới: ItemShots (thời điểm trúng), Admin (Shift+click), Sight, Fields (mặt đất). Sửa: Fields "fixed place", "measured ground" và "crosses a hill" tính theo cỡ thân; ItemShots "weapon arrives" cho vũ khí đôi trúng muộn hơn; ItemShots "blessed spiritshots" lấy lần mạnh nhất vì phép đôi khi bị kháng; ItemShots "blow glows" chấp nhận đòn hụt, vì đòn hụt không sáng, như Java; SkillPackets "Might" và walk_test.py thử lại khi quái đánh đứt phép hoặc cú đánh bị hụt. Chưa xác nhận trên client thật.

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

## Tràn số, geodata thật, giới hạn buff và lệnh gạch chéo (31/12/2026)

- **P.Atk âm.** Vũ khí +50000 cộng buff tốc độ GM (7029) vượt giới hạn int. .NET đổi số quá lớn thành -2147483648, Java giữ ở mức lớn nhất. `Java.Int` làm như Java, dùng cho chỉ số, sát thương và cửa sổ trạng thái.
- **Geodata.** tools/geodata.py chạy MapExtractor của Java và thêm điểm dò từ vị trí NPC, vì bản gốc bỏ sót vài gian nhà (ví dụ hai tiệm ở Giran). Tệp ghi giữa thân người (23,5 trên sàn, bậc 8), nên `GeoEngine.Taller` và `Creature.Settle` cộng trừ theo cỡ thân. NPC cố định lệch dưới 24 giữ vị trí trong dữ liệu.
- **Tư thế chiến đấu.** Trước đây AUTO_ATTACK_STOP được gửi ngay khi quái chết. Nay kéo dài 15 giây sau đòn cuối, như AttackStanceTaskManager (`Pose` trong WorldSession.cs). 
- **Ánh soulshot trên quái.** Gói Attack gửi hạng 6 cho vũ khí S80 và S84, trong khi Java gửi 5 (S) cho cả ba hạng. Người dùng thấy vũ khí hạng S có ánh sáng, vũ khí S84 thì không. `Shots.Mark` nay giới hạn ở 5, chờ xác nhận trên client.
- **Không bắn vào quái sắp chết.** Khi đòn đang bay đủ giết mục tiêu thì chưa ra đòn tiếp (`Creature.Coming`). Đây là khác biệt có chủ ý so với Java, cần thiết vì đòn cung nỏ ở đây trúng muộn hơn.
- **Buff.** Tối đa 20 buff (thêm theo Divine Inspiration), 12 dance/song, 12 hiệu ứng kích hoạt, 24 debuff; cái cũ nhất bị thay.
- **Chênh lệch cấp.** Quái từ cấp 78 giảm sát thương và tăng tỉ lệ kháng với người thấp cấp hơn, theo NPC.ini. Boss và lính của boss không áp dụng.
- **Newbie Guide.** Buff tân thủ cho người và servitor, Blessing of Protection (`World/Novices.cs`).
- **Mang nặng.** Vượt 100% thì không đi được. Mức chậm theo tải đã có từ trước.
- **Nói chuyện từ xa.** Bấm vào NPC ngoài 250 đơn vị thì nhân vật tự chạy tới.
- **Lệnh người chơi.** 61 mount, 88–90 chiến tranh clan, 93 và 97 kênh chỉ huy, 99 tình trạng công thành, 100 án phạt, 114 phụ bản, 126 sinh nhật (`World/SlashReports.cs`). Nhân vật có trước bản này không lưu ngày tạo, nên sinh nhật tính từ lần chạy đầu tiên của bản mới.
- **Kiểm thử.** Bài mới: Limits, RealLand, RealFight, RealTalk. Các bài khác chạy trên đất trống, kể cả khi máy có tệp geodata, vì vị trí của chúng là giả định. Trong `WorldPortGeo.cs`, bài về sói đổi giá trị mong đợi vì sói thấp hơn người 14 đơn vị.

## Biến hình, chiến trường, sự kiện và lệnh GM (31/12/2026)

- **Bảng kỹ năng khi biến hình.** Trước đây client vẫn giữ kỹ năng cũ. Nay bảng đổi sang kỹ năng của hình dạng, gồm cả kỹ năng hủy biến hình (`World/Forms.cs`). Chờ xác nhận trên client.
- **Đợt 1.** Cờ chiến đấu pháo đài, công thành clan hall (`HallSieges.cs`), vũ khí nguyền rủa (`Curses.cs`), Mammon và Seven Signs (`Signs.cs`), Festival (`Festival.cs`), câu cá và cuộc thi (`Fishing.cs`), Dimensional Rift (`Rift.cs`).
- **Đợt 2.** Monster Race và Loto (`Games.cs`), Underground Coliseum và Krateis (`Arenas.cs`), lính đánh thuê (`Mercenaries.cs`), quái quest trong thế giới chung (`Session/Mirages.cs`), Nevit (`Nevit.cs`), Decoy và dấu ấn (`Symbols.cs`).
- **Đợt 3.** Cưới (`Weddings.cs`), lệnh dấu chấm (`Voiced.cs`), cửa hàng khi thoát (`OfflineTrade.cs`), tự chơi (`AutoPlay.cs`), premium và PC Cafe (`Premium.cs`), champion, 11 sự kiện (`Ports/Events`), ba sự kiện do GM mở (`Ports/CustomEvents`).
- **Nhân vật không có client.** `Network/Playing.cs` tách nhân vật khỏi kết nối. Cửa hàng và người tự chơi ở lại, và được mở lại khi máy chủ khởi động. Người mất kết nối khi đang đánh nhau còn đứng đó 15 giây.
- **Lệnh GM.** `AdminMore`, `Sketches`, `Fences`, `AdminServer`, `Reloading`, `Forge`, `GameEvents` trong thư mục World. Hàng rào chặn cả tầm nhìn và đường đi. Bảng dữ liệu dùng `Table<T>`: tệp hỏng thì giữ dữ liệu cũ.
- **Lỗi do bài thử tìm ra.** Quái loại EventMonster không bị coi là quái nên không ai đánh được.
- **Bài thử cũ đã chỉnh.** SiegeGuards (WorldPortServices), FortFlags (WorldPortWars), SignsPriest giả (SignChecks), vị trí byte và bảng câu cá (WorldPortExtras), RealFight (WorldPortLand), QuestMonsters (WorldPortHired), integration.py (bỏ qua gói Nevit và Seven Signs, đọc qua dòng báo nhân vật còn ở lại), gameplay.py (chờ thoát tới 20 giây).
- **Bài mới.** Backstage, Schedules, GameEvents và các nhóm của ba đợt; `Tests/Tcp/stay_test.py` cho cửa hàng khi thoát.
- **Kết quả.** Build 0 lỗi, 0 cảnh báo. world-test 437/437, test 9.959 phép kiểm, game-test đạt, world-smoke 4 giờ mô phỏng không lỗi. TCP: integration, gameplay, party, walk, stay đạt. integration.py rớt một lần khi mọi bộ thử chạy cùng lúc, vì một gói USER_INFO tới xen giữa; bốn lần chạy sau đều đạt. gameplay, party và world-smoke chạy trước thay đổi cuối (điều kiện gọi golem công thành). Chạy trong bản sao của dự án, chưa phải trên client thật.

## Buff khi thoát game, pháo đài, sự kiện và người chơi giả (31/12/2026)

- **Lưu buff.** `World/Keepsakes.cs`. Buff và thời gian chờ kỹ năng được lưu khi thoát, theo từng nghề phụ, và theo chu kỳ CharacterDataStoreInterval. Người tạo buff sau khi vào lại là chính nhân vật, như Java. Hiệu ứng chỉ có trong quest không được lưu.
- **Pháo đài và đổi vật phẩm.** Tiếp tế theo kỳ (`World/Castles.cs`, `World/Stewards.cs`), đổi Echo Crystal và phiếu vũ khí bóng (`Ports/Custom/Exchanges.cs`).
- **TvT, Deathmatch, Capture the Flag.** `Ports/CustomEvents/Skirmishes.cs`, GM mở bằng //event_start.
- **Người chơi giả.** `World/FakePlayers.cs`, `Ports/Custom/FakePlayers.cs`: hình dạng, tên tím, karma, soulshot, đi săn và nhặt đồ, trả lời tin nhắn riêng, tự nói chuyện, 18 người ở Gludio, lệnh fakechat, spawnfake, fakeinfo. Tắt theo cấu hình gốc.
- **Thông báo và phần thưởng PvP.** PvpAnnounce.ini và PvpRewardItem.ini nay có tác dụng. Tắt theo cấu hình gốc.
- **Lỗi cũ tìm ra và đã sửa.**
  - HP, MP, CP và hồi phục của mọi nghề chuyển đều lấy bảng của nghề khởi đầu. Duelist cấp 85 có HP gốc 1.527 thay vì 3.643. Nay mỗi nghề dùng bảng riêng (`Data/player/vitals.tsv`, sinh bằng tools/world_port.py).
  - Buff tăng HP và MP tối đa bị tính hai lần.
  - Thư mục kỹ năng `custom` (8 kỹ năng, gồm Ghost Walking và Unsummon) chưa bao giờ được đọc.
  - Kỹ năng hút máu nay không hồi lại phần sát thương mà CP của đối phương đã chịu, như Java.
- **Bài thử cũ đã chỉnh.** Bài Orders bỏ danh sách ba lệnh được miễn.
- **Bài mới.** Keepsakes, FortSupply, Exchanges, TvT, Deathmatch, CtF, Vitals, Skills, Fakes.
- **Kết quả.** Build 0 lỗi, 0 cảnh báo. world-test 462/462, test 9.959 phép kiểm, game-test đạt, world-smoke 4 giờ mô phỏng không lỗi. TCP: integration, gameplay, party, walk, stay đạt. Chạy trong bản sao của dự án, chưa phải trên client thật.
