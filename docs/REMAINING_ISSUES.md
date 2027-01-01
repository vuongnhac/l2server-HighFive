# Vấn đề còn lại

Con số 846/846 chỉ đếm hai thư mục `ai` (299) và `quests` (547) của Java. Ngoài hai thư mục đó, bộ nguồn còn có:

| Thư mục | Đã có | Ghi chú |
|---|---:|---|
| `instances` | 31/31 | 27 phụ bản trong Ports. Ice Queen's Castle và ba Pailaka do Quests/Instance.cs xử lý trong phiên riêng |
| `conquerablehalls` | 6/6 | World/HallSieges.cs. Chưa đánh thử trên client |
| `events` | 11/11 | Ports/Events. Ngày diễn ra nằm trong Data/world/scripts/events/<tên>/config.xml; theo cấu hình gốc chỉ LuckyPig đang mở, tới 31/12/2030 |
| `custom` | một phần | Đã có cưới, Elpies, Rabbits, Race, TvT, Deathmatch, Capture the Flag, đổi Echo Crystal, đổi phiếu vũ khí bóng, người chơi giả, đổi adena tự động. Có DelevelManager, NoblessMaster, FindPvP (tắt theo cấu hình gốc) và RaidbossInfo. Có FactionSystem, SellBuff, Transmog, Rebirth, Captcha, Scheme Buffer và bảng cộng đồng custom, bật tắt trong config/ini/Custom; chưa thử trên client thật |

271/271 gói tin từ client có nơi nhận. Các con số này không có nghĩa là máy chủ đã ngang Java. Giới hạn của 71 tệp AI cuối nằm trong [conversion-71.tsv](conversion-71.tsv).

## Chưa kiểm chứng

- **Mới thử một phần với client High Five.** Người dùng đang chạy client thật: đi lại, đánh quái, quest, thú và lệnh GM cơ bản. Pet, tàu, Olympiad, bảng cộng đồng, công thành và phần lớn cửa sổ khác chưa được nhìn trên client.
- **Animation kỹ năng.** Thứ tự và thời điểm gói đã khớp Java trong kiểm thử, chưa được xác nhận bằng mắt trên client. Khi dùng kỹ năng lúc đang chạy, Java gửi StopMove, máy chủ này thì chưa.
- **Điều kiện và hiệu ứng kỹ năng.** Mỗi kỹ năng chủ động ở cấp cao nhất đã được áp thử lên người và quái mà không phát sinh lỗi. Phép thử đó không chứng minh con số nào cũng khớp Java. Hình cubic, bẫy và xác quái chưa được nhìn trên client.
- **Chưa đo tải.** Một thế giới đủ quái có khoảng 46.000 đối tượng. Khi không có người chơi, 10 phút mô phỏng mất khoảng 6 giây trên máy phát triển. Chưa đo với nhiều người chơi cùng lúc. Mọi phiên dùng chung một khóa.
- **Geodata thật.** Tệp sinh từ bản đồ client đã chạy trong nhóm bài thử RealLand, RealFight, RealTalk. Chưa được người chơi thử trên client.

## Hệ thống chưa có hoặc còn giản lược

| Phần | Hiện trạng | Ảnh hưởng |
|---|---|---|
| Geodata | Data/geodata sinh bằng tools/geodata.py từ bản đồ client, không nằm trong git. Vùng thiếu tệp coi như đất phẳng, không vật cản, giống Java | Máy khác phải tự sinh tệp |
| Tìm đường | Dùng cách tìm theo ô. Tệp pathnode (PathFinding 1 và 3) chưa đọc, hai giá trị đó cũng dùng cách theo ô | Đường đi có thể khác Java khi có nhiều đường dài bằng nhau |
| Tên bắn | Tầm nhìn chỉ được xét khi bắt đầu đánh, không xét lại khi tên tới nơi | Mục tiêu nấp kịp vẫn trúng đòn |
| NPC hội thoại không thuộc script dùng chung | Mỗi phiên có một bản, giống hệt nhau, đứng yên | Không ảnh hưởng lối chơi |
| Cabal Buffer, Warpgate | Còn chạy trong phiên riêng | Không ảnh hưởng người chơi khác |
| Tiếp cận mục tiêu | Kỹ năng ném xuống đất chưa tự chạy tới | Người chơi phải tự đi tới khi dùng loại kỹ năng này |
| Vũ khí | Kỹ năng nay xét đúng vũ khí đang cầm. Một phần quest cũ vẫn dùng cách tính riêng của phiên | Sát thương của vài quest có thể lệch |
| Hiệu ứng kỹ năng | OutpostCreate, OutpostDestroy, TakeTerritoryFlag đi qua mã tiền đồn và cờ lãnh địa riêng. Lucky và Debuff chỉ là dấu hiệu | Không đáng kể |
| Công thức chiến đấu | Chưa có hệ số cân bằng theo nghề | Sát thương còn lệch Java nếu bật các hệ số này |
| Cubic, bẫy, tích năng lượng | Đã có. Không được lưu khi thoát game (buff thì có). Cubic và bẫy chỉ đánh người chơi khi luật hiện có cho phép | Đăng nhập lại phải gọi lại |
| PvP và karma | Có cờ PvP, karma, rơi đồ, mất kinh nghiệm, bộ đếm công thành. Có thông báo và phần thưởng PvP tùy chỉnh (tắt theo cấu hình gốc). Có AntiFeed cho số PvP và danh vọng clan. Sự kiện ON_PLAYER_KARMA_CHANGED và ON_PLAYER_PVP_KILL chưa được phát | Các phần này tắt theo cấu hình gốc |
| Chỉ số chưa nơi nào đọc | weightPenalty, breath, atkCountMax, skillMastery, movementVuln, bowMpConsumeRate | Một số kỹ năng học được thiếu một phần tác dụng |
| Đánh tàu khi đang ở trên tàu | Trận bị dừng | Không đánh được từ trên khí cầu |

## Cấu hình .ini

Máy chủ đọc các tệp trong Data/world/config/ini. Trong 1.106 khóa mà Java đọc, 1.035 khóa được mã dùng tới (đếm tự động; không phải khóa nào cũng có bài thử riêng). 71 khóa còn lại không có tác dụng:

| Nhóm | Khóa |
|---|---|
| Java có đọc nhưng không dùng (20) | COMMUNITYBOARD_ENABLE_AUCTION, COMMUNITYBOARD_AUCTION_HOUSE_SALE_FEE, ALT_GAME_REQUIRE_CLAN_CASTLE, KNIGHT_REINFORCE_COST, GM_CRITANNOUNCER_NAME, ALLOW_DESTROY_QUEST_ITEM, ALLOW_WAREHOUSE, RETAIL_NON_TRADEABLE_WAREHOUSE, CUSTOM_TELEPORT_TABLE, DECAY_TIME_TASK, LONG_RANGE_GUARD, AGGRO_TERRITORY_CHECK, ALLOW_WYVERN_UPGRADER, RAID_BOSS_RESET_TIME, DEBUFF_OVERRIDES_BUFF, SUMMON_TIME_MULTIPLIER, ALT_ALLY_WITH_CLANS_AT_WAR, ALT_COMMAND_CHANNEL_FRIENDS, GAMESERVER_HOSTNAME, PRECAUTIONARY_RESTART_CHECKS |
| Cần tính năng chưa có (5) | PinSecurity (mật khẩu thứ hai), MultilingualSupport (Java chỉ có dữ liệu tiếng Hy Lạp) |
| Gắn với cách chạy của Java, hoặc chưa áp dụng ở đây (46) | IdManager, LOG_*, DEBUG_*, GMAUDIT, SHOW_*, bộ đệm HTML, deadlock, HWID, cổng và địa chỉ login server, mã hóa gói tin, CUSTOM_*_LOAD |

Những khóa dễ nhầm:

- MaxAggroRange (450) giới hạn tầm phát hiện của quái thường; MaxPAtk và MaxMAtk (999999) giới hạn cả nhân vật GM.
- MaximumOnlineUsers của Server.ini (2000) là giới hạn người chơi; trước đây là 32.
- Lệnh .hellbound chỉ có khi bật HellboundStatus.
- RandomSpawns: nơi không có geodata, quái chỉ dời tới điểm đã biết mặt đất, nên phần lớn đứng yên.

## Gói tin chỉ được nhận

Các gói này có nơi nhận nhưng không làm gì thêm. Phần lớn là vì Java cũng vậy.

| Gói | Vì sao |
|---|---|
| MOVE_WITH_DELTA, REQUEST_PLEDGE_EXTENDED_INFO | Java đọc rồi bỏ qua |
| REQUEST_EX_CHANGE_NAME, REQUEST_PCCAFE_COUPON_USE | Java chỉ ghi log |
| GAME_GUARD_REPLY, REQUEST_HARDWARE_INFO | Được ghi nhận, không có gì dựa vào |
| Ba gói trả lời tuyên chiến, dừng chiến, đầu hàng | Không nơi nào hỏi câu này, nên bị từ chối |
| REQUEST_EX_2ND_PASSWORD_VERIFY, REQUEST_EX_2ND_PASSWORD_REQ | Mật khẩu thứ hai tắt theo cấu hình gốc và chưa có mã |
| BR_EVENT_RANKER_LIST | Java trả về toàn số 0 |

- Cửa hàng điểm (PrimeShop) có mã nhưng đóng theo cấu hình gốc. Chưa có tệp cấu hình để mở. Chưa có cách nạp điểm trong game.
- Quà dimensional có mã nhận quà. Cũng như Java, không nơi nào trong game tặng quà này.
- Hành động báo cáo bot (65) chưa có.

## Lệnh GM

Mọi lệnh trong AdminCommands.xml đều có mã. Giới hạn:

- //reload không nạp lại được: crest, cw, door, dynamicexprate, effect, experience, experienceloss, handler, hitconditionbonus, initialequipment, initialshortcut, karmaloss, levelupcrystal, localisations, mapregion, npc, playertemplate, secondaryauth, skilltree, spawn, staticobject, zone. Lệnh trả lời rằng cần khởi động lại.
- //script_load gọi lại một script có sẵn trong chương trình. Java biên dịch tệp .java. Quest không nạp lại được khi đang chạy.
- //unspawnall và //respawnall cất rồi trả lại NPC của thế giới mở. NPC trong phụ bản không bị đụng tới.
- //delete trên NPC có sẵn chỉ có tác dụng tới khi khởi động lại máy chủ.
- //pledge dismiss bị từ chối khi clan còn giữ lâu đài, pháo đài, hall hoặc liên minh.

## Clan, công thành và bảng cộng đồng

- Lịch công thành, đăng ký, trận đánh và đổi chủ lâu đài đã có. Chưa có circlet lâu đài và trang của NPC 36478.
- Clan tuyên chiến hai chiều được đánh dấu là kẻ địch trên client. Chưa có điểm danh vọng khi hạ người ngoài chiến trường.
- Kho clan theo cấu hình gốc: chỉ người đứng đầu được rút.
- Kỹ năng riêng của từng đội con trong clan chưa tách.
- Bảng cộng đồng chưa có bán hàng, giảm cấp, premium và đấu giá. Các phần này tắt theo cấu hình gốc. Tìm đồ rơi chưa hiện dòng spoil.

## Chưa có bài thử riêng

Pet chăm sóc chủ (BabyPet), trận đánh dùng golem công thành, lời mời hồi sinh, xuống thú cưỡi ở độ cao trên 10.000.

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

- **Công thành clan hall:** vòng loại được đánh thật, vòng cuối có giờ kết thúc riêng, trận bị hủy được xếp lịch lại, danh sách sát thương được xóa sau mỗi trận.
- **Lính đánh thuê:** vé Nephilim dùng được ở mọi lâu đài.
- **Nevit:** bộ đếm bốn giờ được đặt lại khi đăng nhập sau 6 giờ 30. Java tính nhưng không lưu.
- **Vé số:** số người trúng đếm từ vé đã bán.
- **Dấu ấn dưới đất:** thật sự tác động lên người và quái quanh nó, phân biệt bạn và địch.
- **Quái quest do người khác hạ:** vẫn tính cho chủ quest.
- **.gotolove, .banchat, .changepassword:** không để người chơi kẹt; cấm chat không ghi số phút thì cấm vĩnh viễn; mật khẩu mới dài 8 tới 16 ký tự và phải chờ 3 giây giữa hai lần thử.
- **Sự kiện:** thời gian hồi sinh trong tệp sự kiện tính bằng giây. Đồ và biến của sự kiện đã hết được gỡ khi máy chủ khởi động.
- **//server_list_age** đổi độ tuổi. Java ghi nhầm vào loại máy chủ. Loại máy chủ lấy từ ServerListType trong Server.ini.
- **//changename** theo luật đặt tên mới. **//setsex** từ chối Kamael vì mỗi giới có nghề riêng.
- **Rabbits và Race:** sự kiện thỏ kết thúc khi mở rương cuối. Cuộc đua chỉ nhận người đã đăng ký trước giờ chạy.
- **TvT và CtF:** người hồi sinh được bảo vệ 30 giây như Java định làm. Java gọi kỹ năng bảo vệ khi người đó còn chết nên không có tác dụng. Bên bỏ cuộc hết người thì trận dừng sau 10 giây. Mở sự kiện khi nó đang chạy bị từ chối. Tự tử hoặc chết vì quái không gây lỗi script.
- **Deathmatch:** chỉ đuổi vì đứng yên khi người đó còn cách chỗ hồi sinh dưới 100 đơn vị.
- **Người chơi giả:** bị ngã khỏi thú cưỡi thì được cưỡi lại cả khi hồi sinh. Người chơi bấm vào một người giả đang yên bình thì đi tới gần một lần, Java đi theo liên tục. Trong thị trấn không ai đánh được họ kể cả khi tên họ đang tím.

## Giữ nguyên hạn chế của Java

- Giết người chơi giả tên trắng không bao giờ bị karma, vì Java đòi karma của họ phải nhỏ hơn 0. Người chơi vẫn bị tím tên.
- Các mốc tiếp tế pháo đài trôi qua lúc máy chủ tắt không được tính bù.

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
