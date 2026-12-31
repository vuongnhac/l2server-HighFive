# High Five • Bàn giao chuyển đổi Java sang C#

**Bắt đầu tại đây.** Giải nén toàn bộ gói, giữ hai thư mục HighFive và scratch cạnh nhau. Mở HighFive/HighFive.sln. Mã Java L2J Mobius CT 2.6 High Five nằm trong scratch/root. Thư mục này là nguồn đối chiếu và đầu vào của bộ chuyển đổi. Không cần khởi chạy máy chủ Java để chạy bản C#.

## 1. Mốc hiện tại (31/12/2026)

| Phạm vi script | Có mã C# qua build | Chờ chuyển | Tổng |
|---|---:|---:|---:|
| Quest | 547 | 0 | 547 |
| AI | 299 | 0 | 299 |
| Tổng | 846 | 0 | 846 |

Con số này chỉ đếm hai thư mục `ai` và `quests`. Thư mục `instances` đã có đủ 31 phụ bản. `conquerablehalls` và `events` cũng đã đủ. `custom` mới chuyển một phần. Bảng trên đếm tệp qua build. Nó không có nghĩa là toàn bộ máy chủ đã ngang Java. Riêng 71 tệp AI của đợt cuối:

- **COMPILED:** 71/71.
- **IMPLEMENTED:** 71/71, không có hàm rỗng thay cho logic Java. Phần phụ thuộc vào hệ thống chưa có được ghi ở cột RemainingIssues.
- **VERIFIED:** 71/71 bằng kiểm thử hành vi tự động. Chưa có tệp nào được kiểm chứng với client High Five có đồ họa.

Gói tin từ client: 271/271 gói mà Java có xử lý đều có nơi nhận. Một số gói chỉ được đọc, danh sách ở REMAINING_ISSUES.md. Chưa gói nào được kiểm chứng với client thật. Chi tiết ở mục cuối của IMPLEMENTATION_REPORT.md.

Đọc theo thứ tự: [IMPLEMENTATION_REPORT.md](IMPLEMENTATION_REPORT.md), [conversion-71.tsv](conversion-71.tsv), [REMAINING_ISSUES.md](REMAINING_ISSUES.md), [tests-current.txt](tests-current.txt).

## 2. Dựng và thử trên máy mới

Dùng .NET SDK 8 trở lên, kèm runtime .NET 8. Đợt cuối chạy trên Windows 11 với SDK 11.0.101 và runtime 8.0.34. Chạy từ thư mục HighFive. Giữ packages vì HighFive.csproj dùng gói BouncyCastle.Cryptography 2.6.2 cục bộ.

```sh
dotnet build -c Release
dotnet run -c Release --no-build -- test
dotnet run -c Release --no-build -- game-test
dotnet run -c Release --no-build -- world-smoke
dotnet run -c Release --no-build -- world-test 0 1
dotnet run -c Release --no-build -- world-fuzz 0 1
```

`world-test <phần> <số phần>` chia bộ thử để chạy song song, ví dụ 0 10 đến 9 10. `world-test TenScript` chỉ chạy một script.

Kiểm thử TCP tùy chọn dùng Python 3.11+ với pycryptodome. Mỗi bài tự chọn cổng và thư mục tạm.

```sh
python -m pip install pycryptodome
python Tests/Tcp/integration.py
python Tests/Tcp/gameplay.py
python Tests/Tcp/party_test.py
python Tests/Tcp/stay_test.py
```

[tests-current.txt](tests-current.txt) là log đợt phát triển cuối. Client TCP mô phỏng đã đi qua EnterWorld, di chuyển, chiến đấu, làm quest và kiểm tra tổ đội. Chưa xác nhận bằng client đồ họa High Five trên Windows. Xem README.md để biết cách chạy server. Các gói Windows cũ được nhắc trong README đã bị loại khỏi bản bàn giao.

## 3. Sửa hoặc phát triển tiếp

Không còn tệp chờ. Các hệ thống nên làm tiếp nằm trong REMAINING_ISSUES.md. 71 tệp cuối chạy trong thế giới dùng chung (thư mục World, namespace HighFiveWorld). Script ngoài đồng trong Ports/Field cũng vậy. Quest và NPC hội thoại vẫn chạy theo phiên (Session/Adventure.cs). Session/WorldSession.cs nối hai phần.

1. Tạo nhánh hoặc lưu bản gốc trước khi chạy bộ sinh. **convert.py xóa và sinh lại Scripts/*.cs**, sau đó loại những tệp bị lỗi. Không sửa trực tiếp mã sinh trong Scripts.
2. Sửa script thuộc 71 tệp cuối trong Ports. Danh sách nằm ở tools/world_port.py. Trạng thái của thế giới không được đặt trong biến static, vì mỗi bài thử tạo một thế giới mới.
3. Với callback mới, lần theo đăng ký trong Session/ScriptEvents.cs hoặc Session/ScriptScene.cs, nơi gọi trong Session/Adventure.cs và Session/ScriptDispatch.cs, rồi thêm kiểm thử cho sự kiện, thời gian chờ và dọn trạng thái. Chỉ mở bộ lọc trong tools/convert.py khi đã có nơi gọi callback thực sự.
4. Với tệp chuyển thủ công, tạo Ports/TenLop.cs, đăng ký đúng đường dẫn Java vào tập manual trong tools/convert.py. Xem tools/raid_port.py để sao chép HTML và dữ liệu XML. Với quy tắc dùng lại cho nhiều tệp, sửa bộ sinh như tools/field_port.py.
5. Sau khi build lần đầu, chạy các lệnh dưới đây từ HighFive. Bộ sinh dùng dotnet build --no-restore và ghi chẩn đoán vào ../scratch/fail*. Dùng UTF-8 khi đọc nguồn.

```sh
python -X utf8 tools/convert.py ../scratch/root/dist/game/data
dotnet build -c Release
dotnet run -c Release --no-build -- test
dotnet run -c Release --no-build -- game-test
```

6. So sánh coverage.txt với mốc trước theo từng đường dẫn. Kiểm tra đủ 846 tệp vẫn qua build. Đối chiếu pending.tsv và conversion-blockers.tsv, thêm kiểm thử hành vi mới, chạy TCP khi thay đổi luồng chơi và cập nhật tài liệu này.

Gói tin mới thêm vào World/Requests.cs. Clan, liên minh và công thành ở World/Pledges.cs, trạng thái clan ở World/PledgeState.cs, vật phẩm ở World/ItemDesk.cs. Bài thử ở các tệp Tests/WorldPort*.cs.

| Phần | Mã | Bài thử |
|---|---|---|
| Công thành | World/Sieges.cs | Tests/WorldPortSieges.cs |
| Pet, servitor | Session/PetSession.cs và các tệp Pet* trong World | Tests/WorldPortPets.cs |
| Cường hóa và học kỹ năng | World/SkillTrees.cs, World/Skills.cs | Tests/WorldPortSkills.cs |
| Điều kiện kỹ năng | World/SkillConditions.cs | Tests/WorldPortEffects.cs |
| Hiệu ứng, chiến đấu, hồi phục | World/MoreEffects.cs, World/Skills.cs, World/Combat.cs, World/Spirits.cs | Tests/WorldPortEffects.cs |
| Cubic, bẫy | World/Cubics.cs, World/Beasts.cs | Tests/WorldPortEffects.cs |
| Phòng tổ đội, đấu tay đôi | World/PartyRooms.cs | Tests/WorldPortParties.cs |
| Tàu, khí cầu | World/Vessels.cs | Tests/WorldPortVessels.cs |
| Olympiad | World/Olympiad.cs, World/Stadium.cs | Tests/WorldPortOlympiad.cs |
| Bảng cộng đồng | World/Boards*.cs | Tests/WorldPortBoards.cs |
| Lệnh GM | World/Admin*.cs, World/Access.cs | Tests/WorldPortAdmin.cs |
| Chết, PvP, karma, kinh nghiệm | World/Outlaws.cs, World/Leavings.cs, World/Rewards.cs, World/Vigour.cs | Tests/WorldPortOutlaws.cs, Tests/WorldPortRewards.cs |
| Phụ bản | Ports/, danh sách INSTANCES trong tools/world_port.py | Tests/WorldPortStories.cs, Tests/WorldPortFrost.cs, Tests/WorldPortCaverns.cs, Tests/WorldPortDepths.cs, Tests/WorldPortFields.cs |
| Clan hall | World/Halls.cs, World/Stewards.cs | Tests/WorldPortHalls.cs |
| Cấu hình .ini | World/Config.cs, settings() trong tools/world_port.py | Tests/WorldPortSettings.cs |
| Geodata | World/Geo.cs, World/AdminGeo.cs, Session/Steps.cs | Tests/WorldPortGeo.cs, Tests/WorldPortLand.cs |
| Quái dùng chung | World/GameWorld.cs, World/Spawns.cs, Ports/Field/ | Tests/WorldPortFields.cs |
| Lưu buff, tiếp tế pháo đài, đổi vật phẩm | World/Keepsakes.cs, World/Castles.cs, Ports/Custom/Exchanges.cs | Tests/WorldPortKeepsakes.cs |
| TvT, Deathmatch, CtF | Ports/CustomEvents/Skirmishes.cs | Tests/WorldPortSkirmishes.cs |
| Người chơi giả, HP/MP theo nghề | World/FakePlayers.cs, Ports/Custom/FakePlayers.cs, Session/Realm.cs (Vitals) | Tests/WorldPortFakes.cs |
| Bình chọn, điểm boss, đấu giá, gói lẻ | World/Esteem.cs, World/ItemAuctions.cs, World/Extras.cs | Tests/WorldPortExtras.cs |

## 4. Giới hạn cần lưu ý

- Một script ngoài đồng có thể có hai bản: bản dùng chung trong Ports/Field và bản cũ trong phiên. Bản cũ tự dừng khi vào thế giới chung và chỉ phục vụ quái do quest gọi ra. Sửa hành vi ngoài đồng thì sửa trong Ports/Field.
- Script ngoài đồng có trang HTML phải có tên trong danh sách FIELD của tools/world_port.py.
- Geodata không nằm trong git, sinh bằng tools/geodata.py. Chưa đo tải nhiều người dùng thật.
- Mới thử một phần với client High Five có đồ họa.
