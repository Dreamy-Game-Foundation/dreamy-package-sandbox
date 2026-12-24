# Dreamy Package Sandbox

Đây là Unity project dùng các Dreamy package dưới dạng Git submodule trong
`LocalPackages/`. Unity Package Manager tham chiếu chúng bằng đường dẫn local
trong `Packages/manifest.json`, nên cần khởi tạo submodule trước khi mở project.

## Cập nhật package — 2026-12-24

- **Dreamy UI 1.3.0:** button feedback độc lập với click, chín preset asset riêng, preset library/default, Customize và Reset. Default project là SoftPress; đổi default chỉ áp dụng cho nút mới. Reduce Motion tắt chuyển động feedback toàn bộ nút, vẫn giữ click và màu trạng thái. Kéo ScrollRect không phát click rebound. Xem [hướng dẫn UI](LocalPackages/com.dreamy.ui/README.md).
- **Dreamy Audio 1.1.1:** đồng bộ revision đã phát hành cho playback control, request options/voice admission và pointer-down/submit/long-release của AudioButtonTrigger. Giữ version hiện có vì package đã có changelog và tag tương ứng.
- **Dreamy Debugger 0.3.0:** ghi nhận Scene inspection, screenshot/reporting và relay setup candidate; đồng bộ manifest/runtime version. Đây là version source chính thức; kiểm chứng device/performance và quyền phân phối thương mại vẫn được ghi rõ trong release notes. Xem [release notes](LocalPackages/com.dreamy.debugger/Documentation~/RELEASE.md).

Foundation panel minh họa nhiều feedback khác nhau, giữ click bindings và animate Visual con. Sửa Addressables key của Rate Us và bind FeedbackDefinition trực tiếp để tránh null khi bấm Feedback. Imported sample giữ nguyên thư mục phiên bản tại thời điểm import; không tự ghi đè khi tăng package version.

Kiểm chứng UI gần nhất: **30/30 EditMode pass**. Test vào/ra Play Mode gặp lỗi dọn `_ServiceManager`, kể cả sau khi mở scene trống; chưa xác nhận gate này hoặc touch/performance trên thiết bị. Xem [evidence UI](docs/evidence/ui/button-feedback-mobile/verification.json) và [kiểm tra Rate Us/Feedback](docs/evidence/ui/rate-us-feedback-fix/verification.json).

Manifest hiện dùng IvanMurzak MCP **2.2.0** và vẫn có Coplay MCP. Phần thiết lập 1.17.0 bên dưới là lịch sử; kiểm tra manifest/lock và đúng project trước thao tác Editor. Source release dùng tag UI `v1.3.0` và Debugger `v0.3.0`; kiểm chứng và giới hạn được ghi trong evidence.

## UI 1.2.0 và Unity MCP — 2026-12-01

Dreamy UI **1.2.0** thêm **Ignore Time Scale** trong preset và override Auto/Manual để Show/Hide, delay/stagger, MoveFade/ScaleFade vẫn chạy khi `Time.timeScale = 0`. Mặc định tắt; asset hiện có giữ hành vi scaled time. Xem [README UI](LocalPackages/com.dreamy.ui/README.md).

Sandbox thay Coplay bằng `com.ivanmurzak.unity.mcp` **1.17.0** (OpenUPM), plugin dùng local server 9.6.5. CLI 1.14.3 đang cài đã gọi thành công endpoint HTTP; cài CLI tương ứng khi thiết lập máy mới. Unity tự restore dependency NuGet vào `Assets/Plugins/NuGet`. Trong **Window → AI Game Dev**, chọn **Custom**, dùng `http://127.0.0.1:29032`, bật keep connected/server running; MCP client dùng `http://127.0.0.1:29032/mcp`. Cấu hình UserSettings và cấu hình agent là local theo máy, không chứa trong Git; trên máy khác cần thiết lập lại hoặc chọn cổng riêng. Trước thao tác luôn xác nhận `editor.projectPath` là sandbox.

MCP mới đã chạy lại **44/44 test tween EditMode**; chưa kiểm tra trực quan PlayMode/device. [Kết quả và lệnh kiểm tra](docs/evidence/ui/ignore-time-scale/ivanmurzak-mcp/README.md).

## Tutorial 0.3.0 — 2026-11-16

Tutorial nâng từ 0.2.0 lên **0.3.0**: sửa pending checkpoint/retry qua reopen/pause, thêm gameplay/condition bridge, input scopes, diagnostics/events và mẫu tích hợp nhiều thể loại game. Service/view interface, save schema và GUID hiện có được giữ nguyên. Bắt đầu tại [Tutorial quick start](LocalPackages/com.dreamy.feature.tutorial/README.md) hoặc [hướng dẫn mở rộng](LocalPackages/com.dreamy.feature.tutorial/Documentation~/extensibility-0.3.md).

Consumer độc lập đạt **56/56 EditMode + 34/34 PlayMode** trên Unity 6000.4.12f1; sandbox MCP đạt 56/56 EditMode. [Evidence và giới hạn kiểm chứng](docs/evidence/tutorial-extensibility/README.md) ghi rõ visual/device gates còn thiếu. Imported sample cũ trong sandbox giữ nguyên như snapshot consumer; khi import sample mới cần tránh trùng assembly.

## Gói bảo trì ngày 2026-11-06

Đã đồng bộ các revision: Editor Tools **1.1.0**, Economy **0.8.1**, Missions **0.3.1**, Tutorial **0.1.1**, Feedback **0.4.1**. Audio **1.0.5** và Debugger **0.1.2** đã được tăng version cùng source trước đó nên giữ nguyên. Package không đổi source sau lần tăng version gần nhất giữ version hiện tại.

Editor Tools bổ sung **Tools → Dreamy → Capture → Game View Screenshot**, clipboard Windows/Ubuntu và shortcut Clear Save Data. Xem [README Editor Tools](LocalPackages/com.dreamy.editor-tools/README.md) để cài helper clipboard, chạy test và hiểu giới hạn nền tảng. Debugger mở tự động trong Editor/development build; xem [setup/API Debugger](LocalPackages/com.dreamy.debugger/README.md). Config project và imported sample được commit như snapshot đang dùng, không tự ghi đè theo phiên bản package.

Các version trên là chuẩn bị phát hành; commit này không tạo tag hay publish. Sau khi checkout, cập nhật submodule theo revision repo chính. Bảng kiểm tra và checkpoint nằm tại [package maintenance](docs/evidence/package-maintenance-2026-11-06/README.md).

## Dùng Feature, currency và reward

Đọc [hướng dẫn tích hợp và đánh giá mức độ sẵn sàng](LocalPackages/com.dreamy.feature.economy/Documentation~/usage-and-readiness.md)
để cài wallet ở composition root, claim Daily/Missions, cấp currency trực tiếp,
exchange và viết destination cho inventory của game.

Contract hiện dùng lại được cho tài nguyên số nguyên và feature reward trong
scope đã kiểm chứng. Chưa thể kết luận sẵn sàng cho mọi loại game: BigNumber,
server authority, cloud save nhiều thiết bị và IAP thật còn cần adapter/contract
và kiểm chứng riêng. Capability mới trên migration branch chưa tự trở thành release.

Trong sandbox, `GameInstaller.InstallOtherServices` tạo một DatasaveResourceWallet
và inject cùng instance cho các feature. Daily/Missions dùng gateway chứa wallet
đó và DemoItemDestination; card demo không phải production inventory. Lucky
Wheel/Progression và Shop IAP vẫn còn đường wallet legacy.

Gọi service Claim cho reward của feature; không grant thêm sau Claim. Gameplay
cấp currency trực tiếp qua owner khi không có claim transition khác; feature mới
cần recovery bundle phải persist journal. Mua bằng tiền game dùng TryExchange
trong cùng wallet owner. Ví dụ và giới hạn từng đường nằm trong hướng dẫn trên.

## Clone project kèm submodule

Khi clone project lần đầu, dùng:

```powershell
git clone --recurse-submodules <repository-url>
cd dreamy-package-sandbox
```

Lệnh này clone repository chính và checkout đúng revision của mọi submodule.

## Khởi tạo submodule sau khi đã clone project

Nếu project đã được clone nhưng thư mục `LocalPackages/` chưa có nội dung, chạy
tại thư mục gốc project:

```powershell
git submodule sync --recursive
git submodule update --init --recursive
```

Hai lệnh trên:

1. Đồng bộ URL trong cấu hình Git local với `.gitmodules`.
2. Clone các submodule còn thiếu.
3. Checkout mỗi submodule về commit được repository chính ghim lại.
4. Khởi tạo cả submodule lồng nhau, nếu có.

## Các package được clone

| Package | Đường dẫn local | Repository |
| --- | --- | --- |
| `com.dreamy.assets` | `LocalPackages/com.dreamy.assets` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.assets) |
| `com.dreamy.audio` | `LocalPackages/com.dreamy.audio` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.audio) |
| `com.dreamy.core` | `LocalPackages/com.dreamy.core` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.core) |
| `com.dreamy.dataconfig` | `LocalPackages/com.dreamy.dataconfig` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.dataconfig) |
| `com.dreamy.datasave` | `LocalPackages/com.dreamy.datasave` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.datasave) |
| `com.dreamy.editor-tools` | `LocalPackages/com.dreamy.editor-tools` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.editor-tools) |
| `com.dreamy.ui` | `LocalPackages/com.dreamy.ui` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.ui) |
| `com.dreamy.feature.missions` | `LocalPackages/com.dreamy.feature.missions` | [GitHub](https://github.com/Dreamy-Game-Foundation/com.dreamy.feature.missions) |

Kiểm tra trạng thái sau khi khởi tạo:

```powershell
git submodule status --recursive
```

Mỗi dòng bắt đầu bằng khoảng trắng nghĩa là submodule đã được checkout đúng
commit. Dấu `-` ở đầu dòng nghĩa là submodule chưa được khởi tạo; chạy lại lệnh
`git submodule update --init --recursive`.

## Mở project bằng Unity

Sau khi submodule đã được checkout, mở thư mục project bằng Unity. Package
Manager sẽ đọc các dependency `file:../LocalPackages/...` trong
`Packages/manifest.json` và dùng các package local tương ứng.

## Cập nhật submodule

Không dùng `git pull` bên trong một submodule trừ khi bạn chủ ý thay đổi package
đó. Repository chính ghim commit tương thích cho từng package. Để trở về các
commit được ghim sau khi có thay đổi local trong submodule, xem xét và xử lý các
thay đổi đó trước, rồi chạy:

```powershell
git submodule update --init --recursive
```

## Hướng dẫn sử dụng package

Các package dùng author **Dreamy Game Studio**. Mở README của từng package để xem dependency, reference asmdef và cách bootstrap. Trong sandbox, các package đã được cài bằng đường dẫn local; khi mang sang project khác, cài cả dependency Dreamy và các dependency Git như UniTask/DOTween.

| Package | Hướng dẫn |
| --- | --- |
| `com.dreamy.assets` | [README](LocalPackages/com.dreamy.assets/README.md) |
| `com.dreamy.audio` | [README](LocalPackages/com.dreamy.audio/README.md) |
| `com.dreamy.core` | [README](LocalPackages/com.dreamy.core/README.md) |
| `com.dreamy.dataconfig` | [README](LocalPackages/com.dreamy.dataconfig/README.md) |
| `com.dreamy.datasave` | [README](LocalPackages/com.dreamy.datasave/README.md) |
| `com.dreamy.editor-tools` | [README](LocalPackages/com.dreamy.editor-tools/README.md) |
| `com.dreamy.feature` | [README](LocalPackages/com.dreamy.feature/README.md) |
| `com.dreamy.feature.battle-pass` | [README](LocalPackages/com.dreamy.feature.battle-pass/README.md) — local `0.1.0` candidate |
| `com.dreamy.feature.daily-reward` | [README](LocalPackages/com.dreamy.feature.daily-reward/README.md) |
| `com.dreamy.feature.economy` | [README](LocalPackages/com.dreamy.feature.economy/README.md) |
| `com.dreamy.feature.missions` | [README](LocalPackages/com.dreamy.feature.missions/README.md) |
| `com.dreamy.feature.progression` | [README](LocalPackages/com.dreamy.feature.progression/README.md) |
| `com.dreamy.feature.settings` | [README](LocalPackages/com.dreamy.feature.settings/README.md) |
| `com.dreamy.feature.shop` | [README](LocalPackages/com.dreamy.feature.shop/README.md) |
| `com.dreamy.feature.tutorial` | [README](LocalPackages/com.dreamy.feature.tutorial/README.md) |
| `com.dreamy.ui` | [README](LocalPackages/com.dreamy.ui/README.md) |
### Feature và sample

1. Cài package và dependency theo README; thêm Runtime assembly vào asmdef của game.
2. Trong Package Manager, chọn package > Samples > Import. Giữ asmdef của sample; reference assembly sample nếu code game dùng các type của sample.
3. Khởi tạo config/save/audio/wallet theo từng feature trước khi mở UI. Chỉ giữ một bản script/asmdef và một JSON cho mỗi đường dẫn Resources/DataConfig.
4. Với panel kế thừa UIPanel, đặt prefab thành Addressable, khai báo address và dùng PanelManager sau khi bind presenter/service. HUD Economy/Progression và TutorialOverlay cần instantiate/bind riêng.
5. Thay wallet/gateway mô phỏng bằng implementation của game. Build Addressables trước khi kiểm tra player.

Package lucky-wheel đã được checkout và khai báo trong Unity manifest; sample Lucky Wheel Feature được dùng trong Foundation demo.

## Demo các tính năng Foundation

Chạy `Assets/_Project/Scenes/BootstrapScene.unity`, hoàn thành hoặc Skip tutorial tự động, rồi mở demo từ Foundation panel:

| Button | Demo |
| --- | --- |
| Shop / Daily Reward / Settings / Rate Us | Sample có sẵn của package |
| Missions | Sample MissionDemoPanel: giả lập stage win/collect coin, claim thưởng |
| Progression | Sample ProgressionDemoPanel: Complete Stage ho?c Grant XP theo catalog |
| Lucky Wheel | Sample LuckyWheelPanel: spin/reveal, grant vào wallet dùng chung |
| Economy | Sample Wallet Demo: xem coin/gem/gold/chest, Grant 100 Coins và Retry Last Grant |
| Tutorial Demo | Chạy lại walkthrough Foundation với save trong bộ nhớ riêng |

Các feature dùng DataConfig, Datasave và wallet của GameInstaller. Tutorial Demo không xóa save người chơi. Progression sample hiện dùng Sequential và thưởng `currency.gold`; xem số dư trong Economy. Demo platform gateway của Settings/Shop vẫn là giả lập.

UI/logic mới nằm trong `Samples~` của package và bản import tương ứng trong `Assets/Samples`; FoundationFeatureDemos chỉ nối service và navigation. Khi cần dựng lại các prefab demo, dùng `Tools > Dreamy > Sandbox > Build Foundation Feature Demos` ngoài Play Mode và đóng Prefab Stage trước; lệnh này cập nhật Foundation cùng các prefab demo được chỉ định.

## Feedback samples

`com.dreamy.feedback` ?? ???c th?m d??i d?ng submodule trong `LocalPackages`, v?i UPM dependency local. Import **Basic Feedback** v? **Feedback Economy** t? Package Manager; m? scene trong `Generated` c?a t?ng sample. Economy sample c?n Basic Feedback v? Economy/UI/Audio.

Trong sandbox, ch?y `Assets/_Project/Scenes/BootstrapScene.unity`, r?i ch?n **Feedback** trong Foundation. Grant 100 Coins ph?t text/icon/VFX/audio sau khi wallet thay ??i; Retry kh?ng ph?t th??ng/feedback l?n n?a. Feedback d?ng wallet Datasave v? audio c?a bootstrap; coin reward t? c?c feature kh?c c?ng ???c host quan s?t.

D?ng `Dreamy/Sandbox/Build Feedback Samples and Integration` ?? n?i l?i asset demo ???c ch? ??nh. Xem [README Feedback](LocalPackages/com.dreamy.feedback/README.md), [plan](docs/plans/DREAMY_FEEDBACK_PACKAGE_PLAN.md) v? [validation](LocalPackages/com.dreamy.feedback/VALIDATION.md). Feedback 0.2.0 hi?n l? local, ch?a commit/push/tag.

## Sample phiên bản 0.1.1

Các package ở mốc này: Core **1.2.0**, Economy **0.2.1**, Shop **0.1.2**, Feedback **0.4.0**.
Source sample nằm trong Samples~ của từng package. Các thư mục version dưới
Assets/Samples là bản import trước đây, giữ nguyên đường dẫn/GUID; import mới
qua Package Manager dùng version package đã phát hành. Core Demo nhận pool từ
host. Sample Shop Feature cần Feedback cho phần hiển thị thưởng; Shop runtime
vẫn giữ Feedback là tuỳ chọn.

## Phiên bản source 0.2.0 — ngày 15/10/2026

| Package | Phiên bản mới |
| --- | --- |
| Feature | 0.2.0 |
| Economy | 0.3.0 |
| Daily Reward | 0.2.0 |
| Missions | 0.2.0 |
| Progression | 0.1.2 |
| Shop | 0.1.3 |

README các package và sample trong đợt này dùng tiếng Việt. Thư mục sample đã
import giữ nguyên path/version lịch sử và GUID; import mới dùng version package.
Feature runtime không còn dependency DataConfig. Daily/Missions tham chiếu rõ
Feature/Economy mới; save owner và strict receipt giữ nguyên trách nhiệm đã mô tả.

Đây là phát hành source cho phạm vi sandbox offline casual/puzzle đã kiểm chứng,
không chứng nhận mọi consumer, player/device, production inventory hoặc IAP SDK.
Chi tiết thay đổi/giới hạn nằm trong RELEASE_NOTES.md của từng package và evidence
ngày 15/10; các gate PB/Template/rollout chưa chạy vẫn được giữ rõ trong plan.

## Đồng bộ thứ tự version package — 15/10/2026

Các package dưới đây tiếp nối tag SemVer cao nhất đã phát hành bằng một bản patch. Các tag lịch sử được giữ nguyên.

| Package | Version trước | Tag mới |
| --- | --- | --- |
| `com.dreamy.assets` | 0.1.1 | `v1.0.1` |
| `com.dreamy.audio` | 0.1.0 | `v1.0.3` |
| `com.dreamy.dataconfig` | 0.2.1 | `v1.0.1` |
| `com.dreamy.datasave` | 0.2.0 | `v1.0.1` |
| `com.dreamy.editor-tools` | 0.2.2 | `v1.0.1` |
| `com.dreamy.ui` | 0.2.0 | `v1.0.5` |

Các package còn lại giữ nguyên version và tag. Dependency trong các package đó tiếp tục là version tối thiểu đã công bố; sandbox chọn package local qua `Packages/manifest.json`. UI sử dụng Assets 1.0.1. Các thư mục đã import trong `Assets/Samples` giữ nguyên version lịch sử và GUID; import Audio mới sử dụng thư mục 1.0.3.
