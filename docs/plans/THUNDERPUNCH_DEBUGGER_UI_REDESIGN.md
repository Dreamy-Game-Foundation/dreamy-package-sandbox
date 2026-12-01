# ThunderPunch Debugger · Kế hoạch thiết kế lại Runtime và Editor

## Hướng thiết kế

Giữ sidebar trượt bên trái của Runtime. Dùng nền graphite, đường phân cách mảnh và vùng chọn màu slate. Vàng ThunderPunch dành cho vạch tab đang mở và viền focus. Dùng logo ThunderPunch hiện có trong header, với tên trang làm tiêu điểm. Dữ liệu dài như timestamp, stack trace và đường dẫn dùng mono. Toolbar, danh sách và Inspector dùng hàng phẳng, tránh khung lồng nhau để dễ đọc khi nhiều dữ liệu.

| Concept | Bố cục chốt cho triển khai |
| --- | --- |
| [Console và sidebar trượt](../debugger/thunderpunch-ui-redesign/drawer-concepts/runtime-portrait.png) | Menu phủ từ trái lên Console trong portrait. Bấm nền mờ, Back hoặc chọn tab để đóng. Bố cục hình minh họa rộng hơn điện thoại thật. Dùng các kích thước ở dưới khi dựng prefab. |
| [Hierarchy landscape](../debugger/thunderpunch-ui-redesign/drawer-concepts/runtime-landscape.png) | Rail trái, cây ở giữa, Inspector bên phải. Khi thiếu chỗ, chuyển cây và Inspector thành hai bước. |
| [Editor Reports ở dock rộng và hẹp](../debugger/thunderpunch-ui-redesign/drawer-concepts/editor.png) | Sidebar ở dock rộng, dropdown trang ở dock hẹp. Dùng control native và trạng thái thật. Hiện thông báo cần khởi động lại Play Mode ở cả hai kích thước khi cấu hình yêu cầu. |

Các hình được tạo bằng [ImageGen tích hợp](../debugger/thunderpunch-ui-redesign/drawer-concepts/prompts.md). Dựng UI bằng component Unity. Dùng [bộ icon Tabler đã xuất](../debugger/thunderpunch-ui-redesign/icons/manifest.json) khi hiện thực hóa các hình.

[Bộ concept cho cả bảy tab Runtime](../debugger/thunderpunch-ui-redesign/runtime-tabs/README.md) bổ sung bố cục và cách triển khai từng trang. Quy tắc chọn icon component phân biệt API tra icon trong Editor với sprite được phân phối vào Player.

## Tham khảo các package khác

| Package | Cách họ làm | Áp dụng vào ThunderPunch |
| --- | --- | --- |
| [In-game Debug Console](https://github.com/yasirkula/UnityIngameDebugConsole) | Console uGUI dùng danh sách tái sử dụng hàng. Popup nhỏ kéo được khi cửa sổ đóng. | Dùng lại danh sách ảo và Console dock của ThunderPunch. Giữ hàng log gọn, mở nội dung dài bên dưới hoặc trong pane chi tiết. |
| [Runtime Inspector & Hierarchy](https://github.com/yasirkula/UnityRuntimeInspector) | Tìm và chọn object qua Hierarchy, xem field trong Inspector. Package có nhịp làm mới riêng cho cây, tên và kết quả tìm kiếm. | Duy trì cây và Inspector riêng, giữ đường dẫn object và scroll khi quay lại. Đo trước khi thay nhịp cập nhật hiện tại. |
| [Quantum Console](https://www.qfsw.co.uk/docs/QC/articles/quickstart/themes.html) | Theme tập trung cho màu, font và material, có thể thay mà không sửa prefab. | Dùng token ngữ nghĩa cho giao diện sở hữu bởi ThunderPunch. Runtime và Editor cùng vai trò màu, với mapping riêng cho từng renderer và skin. |

Tham khảo hành vi từ tài liệu chính thức của từng package. Luồng đặc trưng của ThunderPunch là **Console → Object trong Hierarchy → Screenshot hoặc Bug Report**. Điều hướng tới object chỉ xuất hiện hoặc khả dụng khi log thật sự có context hợp lệ và quyền đang cho phép.

## Runtime

Giữ tên đích và danh tính tab hiện tại ở mức API. Thứ tự đề xuất khi các tab đều khả dụng là Console, Hierarchy, Cheats, Performance, System Info, Screenshot, Bug Report. Menu là nút luôn thấy ở header. Icon đi kèm chữ. Tab đang chọn có vạch 2 đơn vị và nền chọn. Ẩn tab theo cấu hình/quyền hiện có. Sidebar cho phép cuộn khi chiều cao thiếu chỗ.

| Khung nhìn | Hành vi cần dựng |
| --- | --- |
| Portrait và khung hẹp dưới 600 đơn vị UI | Giữ mốc drawer hiện có trong `MobileMenuController`. Drawer rộng tối đa khoảng 184 đơn vị cộng phần inset hiện có, có scrim nhận input, và tự đóng sau khi đổi tab. Chuyển Hierarchy sang Inspector khi chọn hàng, có Back về chính vị trí trước đó. Console hiển thị chi tiết theo cùng cơ chế khi chiều cao thấp hoặc bàn phím đang mở. |
| Landscape và desktop từ 600 đơn vị UI | Rail trượt bên trái khi mở, không che nút đóng panel. Bật hai pane khi **vùng nội dung còn lại** đủ cho cả hai pane, đề xuất tối thiểu 220 cho danh sách và 320 cho chi tiết. Dùng một pane nếu rail hoặc safe area thu hẹp vùng còn lại. Đo bằng RectTransform, giữ selection khi đổi layout. |
| Các mức density | Bắt đầu với header 48, khoảng đệm 12–16, hàng touch tương tác tối thiểu 44 đơn vị UI, icon 20–22 và control có label. Với desktop dùng hàng 28–36 cho danh sách dày. Quy đổi qua CanvasScaler hiện hữu và kiểm tra trên thiết bị. |

| Tính năng | Thiết kế tương tác |
| --- | --- |
| **Console** | Thanh tìm và bộ lọc severity kèm số đếm. Đưa Collapse, Clear và Dock vào toolbar/overflow theo bề rộng. Hàng một dòng gồm biểu tượng, thời gian, nội dung và số lần lặp nếu có. Chi tiết giữ đầy đủ stack trace và hành động Copy. Giữ đang đọc khi log mới đến và dùng điều hướng Latest sẵn có. Phân biệt Console rỗng với tìm kiếm không có kết quả. |
| **Hierarchy** | Hàng cây, disclosure có vùng bấm riêng, tìm kiếm và Pick nếu hỗ trợ. Inspector có tên, breadcrumb và trạng thái đọc/chỉnh. Nhóm Transform, component và field theo cấu trúc hiện có. Xử lý object biến mất trong lúc chọn bằng trạng thái rõ ràng và đường quay lại. |
| **Cheats** | Search, chọn category và Pinned ở đầu trang. Hiện nhóm trước, ưu tiên typed field, action có động từ, lỗi ngay ở field. Khi sửa bị từ chối, đọc lại giá trị thật. Dùng component hiện có cho card chuyên biệt trên rebuild. |
| **Performance, System Info** | Ưu tiên FPS, frame time, bộ nhớ và đơn vị. Giữ chế độ HUD hiện có, bố cục số ngắn và đồ thị theo dữ liệu có thật. System Info theo cặp nhãn–giá trị có thể đọc/copy. |
| **Screenshot, Bug Report** | Screenshot hiện trạng thái capture, preview gần nhất và các đích Save/Share được platform hỗ trợ. Luồng report hiển thị nội dung đính kèm và trạng thái lưu/gửi riêng. Read only, login, cancel, retry, mất mạng, relock và tất cả trạng thái restore dùng contract hiện tại. |

Nút menu, Close và Back cần focus nhìn thấy, nhãn hoặc tooltip phù hợp và thứ tự tab rõ. Drawer hoặc modal mở thì khóa tương tác phía sau, trả focus về nút mở khi đóng. Escape/Back đi theo thứ tự modal → drawer → màn con → đóng panel, phối hợp routing hiện tại. Mục tiêu thiết kế là 4.5:1 cho chữ thông thường và 3:1 cho viền focus/indicator cần nhận biết. Severity và trạng thái gửi có chữ hoặc hình dạng riêng. Tôn trọng chế độ giảm chuyển động do UI cung cấp, kiểm tra text dài và glyph tiếng Việt trước khi thêm font.

### Đồng bộ Runtime theo concept

- [x] Áp palette xám đen, accent xanh lam dịu và màu serialized đồng bộ trên các prefab Runtime.
- [ ] Duyệt bản concept cập nhật theo thứ tự Shell/Console, Hierarchy, Cheats, Performance, System Info, Screenshot và Bug Report. Giữ drawer bên, thống nhất header, mật độ hàng và vị trí hành động chính.
- [ ] Ghi theo từng tab phần nào trong concept cần chuyển vào prefab hoặc controller hiện có. Giữ GUID, listener, focus, Safe Area và thao tác Back.
- [ ] Đối chiếu ảnh Unity trước và sau với cùng fixture ở 393 × 852 và 852 × 393. Kiểm tab đang chọn, chữ trên nút chính, warning/error, trạng thái khóa và nút cuối trang. Chốt nghiệm thu hình ảnh trước khi dùng ảnh cho Asset Store.

## Unity Editor

Settings mở một utility window cố định 500 × 460 điểm. Header chỉ hiển thị tên công cụ và trạng thái Edit/Play Mode. Sáu tab luôn hiện trên một hàng. General gom Loading mode, Debugger mode, tap trigger, Performance HUD, thao tác mở Game View và phiên bản. Các trang dùng cấu hình của project. Access giữ credential và policy, Cheats hiển thị registry, Performance xem mẫu HUD, Reports ưu tiên đích gửi và trạng thái test. Layout cho chọn một trong tám vị trí tap trigger trực tiếp trong preview Game View.

Với rebuild, dựng shell UI Toolkit trong `DebuggerWindow` và bọc phần Reports hiện có qua `IMGUIContainer` trong đợt đầu. Chuyển từng nhóm sang field bind `SerializedObject` sau khi có kiểm tra Undo/Redo và trạng thái lưu. `ScreenshotWindow` giữ route riêng. Dùng skin native cho form trên light/dark; token ThunderPunch chỉ áp lên phần sở hữu. Với bản độc lập, dùng quy ước UI Toolkit từ `LogMonitorWindow` và giữ lifecycle của `ReportingSetupWindow`. Chỉ hiện những mục có dữ liệu hoặc tính năng tương ứng trong build mục tiêu. [Unity 6 về IMGUIContainer](https://docs.unity.com/en-us/engine/6000.0/manual/uitoolkits/uielements/uie-element-ref/uie-uxml-element-imguicontainer).

## Asset và renderer

- **Tabler Outline 3.34.1** cung cấp 21 glyph cho tab, thao tác, cây và severity. Nét 2/24, cùng kiểu và đủ dày cho UI nhỏ. Lucide là phương án có silhouette tương đương, với lưu ý notice ISC và Feather MIT tùy icon. Unity native dùng cho object picker, enum và form Editor. [Tabler](https://github.com/tabler/tabler-icons/releases/tag/v3.34.1), [Lucide license](https://lucide.dev/license).
- PNG đã xuất là trắng, RGBA nền trong, 48 × 48. Giữ file SVG và MIT notice trong bộ nguồn. Runtime import **Sprite (2D and UI)**, Single, Full Rect, alpha, Clamp, bilinear, không mipmap, không compression với icon nhỏ. Tint từ token. Nếu dùng chung atlas của shell, đo batches trước/sau và giữ padding linh hoạt theo import. Editor dùng PNG hoặc Sprite như ảnh 16–20 đơn vị. [Unity 6 Sprite Import Settings](https://docs.unity.cn/6000.0/Documentation/Manual/texture-type-sprite.html).
- Runtime uses neutral dark surfaces: background #202020, surface #292929, control #353535, border #666666, selected #3C4B5A, accent #8CB4DE and primary #365F87. Primary text #EBEBEB and secondary text #B3B3B3.
- Sandbox dùng Unity `6000.4.12f1`, manifest và lock cùng ghim `com.thunderpunch.debugger` vào `LocalPackages/com.thunderpunch.debugger-rebrand`, có uGUI `2.0.0`. Smoke test bản Unity `6000.0` trước khi xác nhận mức hỗ trợ tối thiểu. Thiết kế Runtime rebuild dùng uGUI và primitive sẵn có. Bản độc lập Runtime đang dùng IMGUI trong `DiagnosticsOverlay`; thực hiện bố cục bằng renderer này trước, chỉ cân nhắc thay renderer nếu spike đo được giới hạn.

## Trạng thái hiện tại và bước tiếp theo

Cập nhật theo XML và ảnh concept-layout-review trên Unity 6000.4.12f1. PlayMode đạt 118/118, kiểm header cuối đạt 1/1. Các ô được tick ghi phạm vi triển khai hoặc ca kiểm cụ thể. Những hạng mục gộp nhiều yêu cầu vẫn để mở nếu chỉ hoàn thành một phần.

| Phase | Đã làm | Còn mở |
| --- | --- | --- |
| 0 | Fixture và log kiểm thử | Baseline Profiler và đủ ảnh trạng thái |
| 1 | Palette, 9 icon điều hướng, drawer và reflow | Typography, focus và bộ icon thao tác đầy đủ |
| 2 | Console toolbar hai hàng, tiêu đề log, Copy/Inspect, breadcrumb và Inspector responsive | Ma trận đầy đủ cùng fixture và bàn phím/touch trên thiết bị |
| 3 | Cheats ba mức bố cục, chevron sprite, Performance/HUD, System Info nhóm chính và foldout | Ma trận trạng thái đầy đủ, HUD gesture và thiết bị thật |
| 4 | Dropdown preset, preview, danh sách saved reports, pipeline | Duyệt state empty/error/success và export trên thiết bị |
| 5 | Settings cố định, tab luôn hiện, cấu hình project, Screenshot Window | Light skin, DPI, save/reload qua giao diện |
| 6 | Regression, clean consumer và Windows smoke tại revision đã ghi | Performance, thiết bị và nghiệm thu hình ảnh |
| 7 | Archive QA nội bộ và import sample | Quyền phân phối, nâng cấp và ứng viên Store |

**Đã hoàn tất lượt chỉnh bố cục Console và Hierarchy của Phase 2.** Các ca nghiệm thu thiết bị và ma trận trạng thái còn mở được giữ nguyên bên dưới.

- [x] Console — bố cục search/severity, Collapse/Dock/Clear và tiêu đề log/stack trace. Kiểm thử và ảnh của đợt 2026-12-01 ghi ở cuối plan.
- [x] Hierarchy — breadcrumb object, thứ bậc component và khoảng cách field. Kiểm thử và ảnh Simulator của đợt 2026-12-01 ghi ở cuối plan.
- [ ] Chụp cùng fixture ở 393 × 852 và 852 × 393, drawer mở/đóng, đối chiếu trực tiếp ảnh concept.
- [ ] Sau đó rà Cheats → Performance → System Info → Screenshot → Bug Report theo cùng tiêu chí.

## Thứ tự triển khai

Sandbox duy trì một checkout ThunderPunch tại `LocalPackages/com.thunderpunch.debugger-rebrand` và giữ package ID `com.thunderpunch.debugger`. Dùng checkout này cho QA và chuẩn bị bản thương mại sau khi rà quyền phân phối. Bản độc lập ở revision `905fd34` là lịch sử tham chiếu.

| Phase | Phụ thuộc | Bàn giao |
| --- | --- | --- |
| 0 · Baseline | Concept và icon đã có | Fixture, ảnh gốc, số đo và kiểm kê tham chiếu |
| 1 · Runtime shell | 0 | Token, sprite, sidebar và xử lý input |
| 2 · Console và Hierarchy | 1 | Luồng tìm log → xem object và Inspector |
| 3 · Cheats, Performance và System Info | 1 | Ba tab có dữ liệu thật, HUD và pin |
| 4 · Screenshot và Bug Report | 1, 2 cho ca từ log | Capture, restore, lưu báo cáo và trạng thái gửi |
| 5 · Unity Editor | 0, token từ 1 | Settings, Reports và Screenshot Window |
| 6 · Nghiệm thu rebuild | 1–5 | Bản QA nội bộ đã kiểm lại trên fixture và thiết bị mục tiêu |
| 7 · Ứng viên Asset Store | 6 | Gói cài sạch từ checkout duy nhất và hồ sơ quyền phân phối |

Đánh dấu một mục sau khi có kết quả của đúng package và revision. Nếu môi trường thiếu công cụ hoặc thiết bị, để ô mở và ghi ca chưa chạy, lý do và bằng chứng thay thế nếu có. Ảnh concept dùng để duyệt thiết kế. Các ngưỡng layout trong kế hoạch dùng để kiểm trên Unity thật.

### Phase 0 · Baseline và fixture

**Triển khai**

- [ ] Ghi Unity version, package path, revision, manifest/lock và input backend. Với sandbox, xác nhận Dreamy và SRDebugger ở Mode Off. Với clean consumer, chỉ cài checkout ThunderPunch cần kiểm tra.
- [ ] Dùng [HierarchyInspectorLab](../../Assets/_Project/Scenes/HierarchyInspectorLab.unity) cho cây và Inspector. Dùng Quick Start sample cho Cheats. Dùng config fixture, dữ liệu tổng hợp và thư mục lưu riêng cho log, ảnh và report.
- [ ] Tạo ba trạng thái dữ liệu rỗng, điển hình và dài. Có log lặp, stack trace dài, log có/thiếu object context, object bị hủy khi đang chọn, kiểu component thiếu script, config đã khóa và mở khóa.
- [ ] Kiểm kê các route mở tự động/thủ công, prefab và catalog, PIN/modal, dock/HUD, CanvasScaler và SafeArea. Ghi GUID, fileID, field cấu hình, menu path và tab ID đang được tham chiếu.
- [ ] Chụp bảy tab ở 393×852 và 852×393 cùng Settings/Reports tại dock 440/720/1080 điểm. Ghi thêm drawer mở, PIN, HUD, capture preview và report lỗi.
- [ ] Lấy baseline p95 CPU frame time, GC/frame, Canvas rebuild, batch count và số row live cho UI đóng, mở đứng yên, log burst, cuộn log/cây và đổi tab. Lưu số log/object, tốc độ burst, thời gian đo và cấu hình Profiler để chạy lại cùng điều kiện.

**Nghiệm thu**

- [ ] Lưu compile log và kết quả các ca startup, drawer, log → Hierarchy, capture/restore và report hiện có. Ghi các lỗi baseline, rồi chốt ngưỡng biến động performance dựa trên các lần đo lặp.
- [ ] Nếu harness sandbox gặp BOM của asmdef StompyRobot.SRF, ghi lỗi harness và lấy kết quả compile/fixture từ Unity đúng checkout. Giữ snapshot config, ảnh và thông số đủ để chạy lại.

### Phase 1 · Token, icon và Runtime shell

**Triển khai**

- [ ] Đưa palette, spacing, typography và trạng thái selected, hover, focus, disabled, warning, error về lớp presentation. Tái dùng row, separator, button, input và section header giữa các tab.
- [ ] Nhập 21 PNG Tabler theo manifest. Giữ MIT notice, GUID cũ và prefab references. Set glyph Runtime 20–22 đơn vị UI, Editor 16–20. Tắt raycast của icon trang trí.
- [ ] Cập nhật nguồn tạo prefab trong DebuggerWorkspaceAssets / DebuggerRedesignAssets. Lưu đúng prefab qua Editor và kiểm diff serialized reference sau khi lưu lại.
- [x] Dùng DefaultTabs, DebugTabController và MobileMenuController hiện có. Giữ nút menu và Close trong header. Thêm vạch chọn, nhãn và cuộn rail khi thiếu chiều cao. Áp dụng filter quyền/tab availability trước khi chọn trang.
- [x] Ở khung hẹp, drawer phủ và scrim nhận input. Khi đủ rộng, mở thành rail và thu vùng nội dung. Tách transform chạy animation khỏi layout. Dừng cập nhật animation khi ổn định.
- [x] Đo chiều rộng nội dung sau safe area và rail. Dùng một pane khi dưới tổng tối thiểu của hai pane và divider/padding. Giữ selection/scroll khi resize. Giữ một chủ thể áp inset cho mỗi cây UI.
- [ ] Xử lý Escape/Back theo thứ tự modal → drawer → màn con → panel. Drawer đóng trả focus về nút mở. Shell đóng trả input về game theo hành vi cũ.

**Nghiệm thu**

- [x] Chạy LandscapePanelKeepsNavigationSearchAndCloseInsideViewport, SidebarRowsStayInsideRailWithInsetAndRotation, HamburgerOpensAndClosesSidebarWithPausedGame và DrawerStartsClosedAndHudDefaultsBottomLeft.
- [ ] Thử chọn đủ tab, mở/đóng liên tục, xoay lúc drawer đang chạy, bấm scrim và Back. Kiểm notch hai phía, click thật vào nút Close, PIN/passphrase và focus bằng bàn phím.
- [ ] Mở lại prefab và scene để kiểm không mất listener, reference hoặc Missing Script. Chụp shell mở/đóng ở portrait và landscape.

### Phase 2 · Console và Hierarchy

**Console**

- [x] Gắn search, severity và số đếm vào nguồn log đang dùng. Giữ Collapse, Clear, Dock và Latest. Toolbar hai hàng vừa các viewport đã kiểm tra, chưa cần overflow ở các kích thước này.
- [x] Giữ danh sách ảo của ConsoleLogControl. Tách selection khỏi row tái sử dụng. Hiện hàng rút gọn và stack trace đầy đủ trong detail. Copy lấy nội dung đầy đủ.
- [ ] Khi đọc log cũ, giữ selection và scroll dưới burst. Xử lý entry lọc mất, hết vùng lưu hoặc Clear. Phân biệt không có log với tìm kiếm không khớp.
- [x] Bật Open in Scene khi log có context còn hợp lệ. Điều hướng chọn đúng object và báo trạng thái rõ khi object đã mất hoặc quyền cản thao tác.

**Hierarchy**

- [x] Tái dùng SceneTabController và pool row. Wide có cây + Inspector. Narrow chuyển cây → Inspector và Back về cùng filter, nhánh đã mở, selection và vị trí cuộn.
- [x] Tách disclosure khỏi thao tác chọn. Dùng breadcrumb, component header, trạng thái read-only và lỗi cạnh field. Giữ logic draft/apply/cancel và cập nhật giá trị từ object thật.
- [ ] Dùng HierarchyComponentIcons theo full type name trước, rồi InspectorComponentCatalog. Chốt glyph Runtime cho Transform, Camera, Audio Listener, Collider và script từ sprite đã duyệt. Native Unity icon chỉ tra trong Editor assembly.

**Nghiệm thu**

- [x] Chạy WorkspaceUiTests cho Console, ConsoleContextOpensHierarchyAndSelectsTheLoggedObject trong VisualThemeTests, SceneInspectionUiTests và các ca liên quan trong SceneInspectionQuickEditTests.
- [ ] Thử lọc log → Copy → mở đúng object → chỉnh hợp lệ → quay về đúng chỗ đang đọc. Lặp với object bị hủy, quyền bị thu hồi, bàn phím mở và resize qua ngưỡng reflow.
- [ ] Chụp Console với stack trace dài và Hierarchy có cây sâu ở portrait, landscape và desktop. Cuộn tới dòng cuối và kiểm hành động cuối còn tới được.

### Phase 3 · Cheats, Performance và System Info

**Triển khai**

- [x] Cheats dùng OptionsTabController và registry. Giữ stable ID, category, pin, confirm và typed controls. Khi hẹp, balance/description xuống hàng, amount và action vẫn thao tác được.
- [x] Bao đủ bool, số, enum, string, read-only, action và hai loại card có sẵn ở rebuild khi host đăng ký. Khi setter reject/throw, hiện lỗi tại field và đọc lại giá trị có thẩm quyền. Refresh không phát sinh write.
- [x] Performance dùng nguồn đo hiện hành, gắn nhãn đúng FPS, frame time và loại bộ nhớ. Giữ Off, FPS Only, Compact và Detailed cùng drag, tap-to-cycle, đóng HUD và lưu vị trí.
- [x] System Info dùng hàng key/value chỉ đọc. Nhóm Build, Device, Display và Graphics. Reflow một cột khi hẹp, giữ khả năng đọc giá trị dài và trạng thái dữ liệu thiếu. Có foldout; Copy giữ đủ dữ liệu khi nhóm thu gọn.

**Nghiệm thu**

- [x] Chạy ca resource/pin/confirm trong WorkspaceUiTests, setter từ chối và missing shader trong VisualThemeTests, preference restart trong StartupPreferencesTests.
- [ ] Thử registry rỗng, đăng ký trễ, owner dispose và đối tượng bị đổi từ ngoài trong lúc confirm. Relaunch giữ preference hợp lệ và không chạy lại action.
- [ ] Chụp Cheats với số và nhãn dài, bốn mode HUD và System Info. Kiểm HUD drag, thu gọn, clip và input game đi qua vùng HUD không tương tác.

### Phase 4 · Screenshot và Bug Report

**Triển khai**

- [x] Với ScreenshotTabController, cho Preset, Delay và Capture lên đầu. Giữ target list của Custom UI. Tách Hide UI, restore timer và shutter khỏi preset capture.
- [x] Last capture có thumbnail, metadata và View. Mở thư mục, Save hoặc Share theo capability từng platform. Giữ storage management có xác nhận xóa và vòng đời texture.
- [x] Nối trạng thái pending, success, cancel, error và restore với service. Chặn thao tác gửi/chụp trùng. Giữ phục hồi UI khi đổi scene, mất focus, relock hoặc capture hủy.
- [x] Với BugReportTabController, tổ chức form mô tả, screenshot đính kèm và danh sách saved/outbox. Local Only hiện trạng thái lưu cục bộ. Direct QA phân biệt saved, pending, sent và failed. Giữ kiểm tra quyền, test, send và retry theo cấu hình.
- [x] Dùng fake transport cho ca lỗi mạng và test delivery. Dữ liệu fixture đủ để kiểm trạng thái, ảnh và receipt mà không dùng credential thật. Giữ manual hide khi report capture lồng.

**Nghiệm thu**

- [x] Chạy ScreenshotModeTests cho action ở portrait/landscape, Keep/Custom/Clean, hide độc lập, relock và capture pixels. Ưu tiên PrimaryActionsStayVisibleInPortraitAndShortLandscape và PngContainsGameplayWithUiKeptAndCleanPixelsWithTargetsHidden.
- [x] Chạy ReportPipelineTests, ReportDispatcherTests, ReportPanelSavesManualDraftAndAutoGroupsRepeatedErrors, ReportPanelSendsInOneTapAndRetainsOfflineReports và ReportActionsRemainReachableInCompactAndPortraitViews.
- [ ] Thử capture → preview → export theo platform, hide → restore, Local Only → report đã lưu và Direct QA offline → reconnect → retry. Kiểm mỗi thao tác sinh đúng một kết quả.
- [ ] Chụp các trạng thái empty, pending, lỗi và thành công ở màn hẹp/rộng. Ghi riêng kết quả Gallery/Share trên thiết bị và delivery thật nếu được đưa vào phạm vi release.

### Phase 5 · Unity Editor

**Triển khai**

- [x] Mở một utility window cố định trong DebuggerWindow, luôn hiện sáu tab và dùng cấu hình project. Giữ menu path và deep link Cheats/Reports.
- [ ] Sắp lại sáu trang General, Access, Cheats, Performance, Reports và Layout. Dùng native controls với SerializedObject. Giữ hành vi lưu, Undo/Redo và thông báo restart Play Mode khi cấu hình yêu cầu.
- [x] Giữ form Reports phức tạp qua IMGUIContainer trong lượt đầu. Chuyển từng phần sau khi có ca bind, đổi config và báo lỗi đúng. Hủy callback/lịch đang chờ khi đổi config, đổi trang nếu cần hoặc đóng window.
- [x] Giữ route ScreenshotWindow. Khi Play Mode, capture/preview/restore dùng trạng thái thật. Khi Edit Mode, hướng dẫn người dùng vào Play Mode.
- [ ] Nếu trang Editor có danh sách component, dùng EditorGUIUtility.ObjectContent trong Editor assembly. Kiểm fallback generic, light/dark và kích thước glyph.

**Nghiệm thu**

- [x] Chạy ReportSetupTests, gồm kiểm menu/tab đồng index và gate Direct QA. Kiểm Undo/Redo khi đổi vị trí trigger.
- [ ] Thử tạo cấu hình qua hộp thoại, save/reload và khôi phục trạng thái cửa sổ qua domain reload.
- [ ] Thử Reports với config rỗng, Local Only, Direct QA, test success/error/timeout giả lập, đổi config và đóng cửa sổ giữa lần test.
- [ ] Chụp General, Reports và Layout ở light/dark, DPI 100/150%. Kiểm thứ tự tab, nhãn dài, cuộn dọc và thao tác chọn trigger bằng bàn phím. Kiểm reflow riêng của Screenshot Window.

### Phase 6 · Tích hợp và nghiệm thu rebuild

- [x] Compile và chạy toàn bộ EditMode/PlayMode trong clean consumer. Kiểm diff của hai prefab đã chỉnh màu và đối chiếu GUID, fileID, tham chiếu cùng .meta.
- [ ] Hoàn tất kiểm scene override và ca kiểm callback trùng qua nhiều lần mở cửa sổ.
- [ ] Chạy luồng QA từ đầu đến cuối trên fixture. Mở khóa → lọc log → chọn object → dùng cheat → bật HUD → capture PNG → lưu report local → thử retry bằng fake transport → relock. Lặp các nhánh hủy và quay lại gameplay.
- [ ] Dùng ma trận dưới để kiểm cả bảy tab, modal, dock/HUD và Editor. So ảnh thật với concept về thông tin, thứ bậc, focus, màu, density và thao tác. Ghi sai khác có chủ đích.
- [ ] Đo lại bằng cùng fixture và điều kiện Phase 0. So p95, GC, batches, Canvas rebuild và số row live. Điều tra phần vượt ngưỡng đã chốt và đo lại sau khi sửa.
- [x] Chạy Windows x64 Development và Release smoke từ gói QA nội bộ. Xác nhận vào Console sau khi nhập PIN ở Development và xác nhận startup payload vắng trong build Release với cấu hình mặc định.
- [ ] Kiểm thiết bị thật cho insets, touch, bàn phím, capture/restore và HUD trên platform sẽ công bố.
- [ ] Ghi candidate revision, ghi chú thay đổi và rollback về revision baseline. Kiểm config cũ mở lại được khi rollback.

### Phase 7 · Ứng viên Asset Store từ checkout ThunderPunch duy nhất

**Triển khai**

- [ ] Dùng bản ThunderPunch hiện nạp từ `LocalPackages/com.thunderpunch.debugger-rebrand` làm nguồn duy nhất. Rà từng tệp dự định đóng gói, gồm source, prefab, icon, font và sample. Ghi quyền, notice và phạm vi của từng nhóm.
- [ ] Thay đúng phần cần thiết nếu chưa xác nhận được quyền phân phối. Giữ API, GUID, prefab bindings và hành vi đang dùng qua các ca regression. Dùng bản độc lập lưu trữ làm tài liệu tham khảo khi cần triển khai lại một phần.
- [ ] Đóng gói theo [kế hoạch Asset Store](THUNDERPUNCH_DEBUGGER_ASSET_STORE_2026-11-27.md) và [sync policy](../debugger/sync-policy.md). Cập nhật README, Quick Start, changelog, notice và ảnh của chính ứng viên.

**Nghiệm thu**

- [x] Cài archive QA nội bộ vào clean consumer chỉ có ThunderPunch. Kiểm package ID, dependency, compile, EditMode/PlayMode và Windows build.
- [x] Import Debugger Quick Start qua Package Manager API từ archive QA. Unity import đủ 13 file C# và link.xml.
- [ ] Kiểm nâng cấp qua cấu hình cũ thực tế và hoàn tất nghiệm thu archive đủ quyền phân phối.
- [ ] Kiểm Development/Release gates cho QA overlay, controls và sender. Chạy Unity 6000.0 trước khi xác nhận mức hỗ trợ tối thiểu mới và kiểm thiết bị cho platform có trong listing.
- [ ] Lưu SHA-256, revision, test receipts và bản có thể rollback. Kết quả của archive độc lập trước đây chỉ dùng làm lịch sử.

## Ma trận nghiệm thu chung

| Nhóm | Ca tối thiểu | Điều kiện pass |
| --- | --- | --- |
| Runtime portrait | 320×568 và 393×852, text dài và bàn phím mở | Nút chính chạm được, focus và Back đúng, không chồng/ẩn nút |
| Runtime landscape | 852×393, xoay đi và về, hai phía notch | Rail và Close trong vùng tương tác, reflow giữ filter/selection, tới được mục cuối |
| Runtime desktop | 1280×720 hoặc 1920×1080, chuột/bàn phím, khóa/mở | Hai pane đúng ngưỡng, Escape/Tab đúng, dock/HUD và input game đúng hành vi |
| Unity Editor | Settings 500 × 460 điểm, light/dark, DPI 100/150% | Một cửa sổ, sáu tab, menu, scroll và Undo hoạt động. Kiểm reflow riêng cho Screenshot Window |
| Performance | Cùng fixture Phase 0 ở các trạng thái đóng, idle, burst, cuộn và đổi tab | Có giá trị baseline/candidate và delta. Xử lý phần vượt ngưỡng đã chốt |
| Build và thiết bị | Clean consumer, Development/Release theo platform được công bố | Build log đúng revision và test thao tác native cho capability cần chứng minh |

Đo bằng đơn vị CanvasScaler và RectTransform thực tế. Dùng 44 đơn vị UI làm mục tiêu ban đầu cho touch target và kiểm vùng chạm hiệu dụng trên thiết bị. Kiểm độ tương phản trên màu render thật. Ghi riêng bằng chứng Simulator, Play Mode và thiết bị thật.

## Checklist bàn giao

- [ ] Mỗi phase có revision/package path, Unity version, config/fixture, lệnh chạy hoặc thao tác, kết quả và lý do skipped. Lưu XML, log và ảnh kèm trạng thái tab/viewport. Số đo performance kèm fixture và điều kiện thu thập.
- [ ] Dùng Test Runner hoặc bridge của Editor đang mở đúng project. Khi chạy batch, dùng project phù hợp không bị Editor khác giữ. Với rebuild lọc theo namespace ThunderPunch.Debugger.Tests và class/method của phase.
- [ ] Kiểm GUID/binding và dependency trong Runtime assembly. So layout và input bằng ảnh thật ngoài Assets. Giữ trạng thái QA, dữ liệu fixture và credential test trong phạm vi đã định.
- [ ] Ghi trạng thái theo revision. Phase 6 nghiệm thu nội bộ. Phase 7 xác nhận phạm vi có thể công bố từ cùng codebase.

Ghi một hàng cho mỗi ca hoặc nhóm ca chạy cùng cấu hình.

| Phase / ca | Package + revision | Editor/Player + config | Lệnh hoặc thao tác | Kết quả | XML, log hoặc ảnh | Thiếu / việc tiếp theo |
| --- | --- | --- | --- | --- | --- | --- |
| 1 / drawer khi game pause | Rebuild + revision đang thử | Play Mode, 852×393, fixture | `VisualThemeTests.HamburgerOpensAndClosesSidebarWithPausedGame` | Chưa chạy | — | Điền sau khi dựng shell |

## Kiểm tra đã thực hiện

- Unity 6000.4.12f1 Windows batchmode trên project scratch dùng uGUI 2.0.0. Kết quả `THUNDERPUNCH_DESIGN_SMOKE_PASS`, exit 0. Import đủ 21 Sprite Single 48×48. Gắn một sprite vào uGUI Image và set tint. Tạo được UI Toolkit ObjectField, DropdownField, IMGUIContainer và Image tham chiếu cùng texture.
- Unity 6000.4.12f1 trả icon native cho Transform, Camera, Audio Listener, Box Collider và các component được thử trong phiên Editor. Kết quả scratch `THUNDERPUNCH_NATIVE_ICON_SMOKE_PASS`, exit 0. [Chi tiết và quy tắc chọn sprite Player](../debugger/thunderpunch-ui-redesign/runtime-tabs/README.md).
- Kiểm SHA-256 của SVG, PNG và MIT notice, nội dung RGBA 48×48, alpha trong và pixel màu trắng. Các cặp màu dark chính đo được 14.42:1 cho chữ chính trên background, 7.03:1 cho chữ phụ trên toolbar, 11.00:1 cho chữ trên selected và 6.94:1 cho focus trên selected.
- Layout thật, khả năng thao tác, light skin, mobile và hiệu năng thuộc các đợt nghiệm thu ở trên. Harness project-inspect của sandbox hiện báo lỗi parse BOM trong asmdef vendor StompyRobot.SRF.

## Tiến độ triển khai

| Phạm vi | Đã thực hiện | Còn mở |
| --- | --- | --- |
| Baseline | Ba ca PlayMode trong sandbox và ảnh Cheats 1280×720, 852×393, 640×300, 393×852. | Baseline ảnh đủ tab và số đo Profiler cùng thiết bị. |
| Runtime | Sidebar graphite, 9 sprite có MIT notice, thứ tự 7 tab và marker chọn. Console và Hierarchy chuyển pane theo kích thước thật. Cheats dùng surface mới. Performance giữ bốn mode, Screenshot tách preview khi đủ rộng, Bug Report tách form và lịch sử. System Info hiển thị hai cột khi đủ rộng và một cột khi hẹp. | Đối chiếu toàn bộ ảnh theo state, assistive input và thao tác native trên thiết bị. |
| Unity Editor | Settings UI Toolkit mở một utility window cố định, luôn hiện sáu tab và lấy cấu hình của project. General, Access, Performance và Layout dùng SerializedObject. Screenshot Window dùng control native và đổi từ một cột sang hai vùng khi đủ rộng. Reports giữ form IMGUI trong shell. | Ma trận Light skin, DPI và ca tạo/lưu lại cấu hình qua giao diện. |
| Bản độc lập | Sidebar IMGUI, trang riêng cho Performance, System Info, Screenshot và Reporting Setup cuộn được khi dock hẹp. Consumer cài archive pass 25/25 EditMode. | Đối chiếu renderer qua ảnh thực tế và hoàn tất các gate nâng cấp/Store. |

- Sandbox pass 6/6 PlayMode của lượt kiểm sidebar. MCP timeout ở lượt sau trong khi Editor đổi phiên lúc reload, nên chạy tiếp trên consumer tách riêng. Đã đưa Editor về scene BootstrapScene.
- Consumer rebuild Unity 6000.4.12f1 pass 13/13 PlayMode ở lượt nhóm cho reflow, Hierarchy, Cheats, HUD, Screenshot và Reports. Reports Editor pass 35/35 EditMode. Sau chỉnh wrap Console, contrast Report và idle drawer, nhóm kiểm tập trung sau cùng pass 5/5. FileID của các prefab sửa được giữ nguyên.
- Windows Development và Release của bản độc lập build pass. Lượt Release đầu hết dung lượng ổ C, chạy lại thành công với output và thư mục tạm trên ổ D. Kiểm DLL thấy các method DrawNavigation, OnGUI và CaptureStandalone trong Development và vắng trong Release.
- Archive UPM độc lập 0.3.0-preview.2 dùng để kiểm cục bộ có SHA-256 `205c7d426984449ca0514bc96d148cf9236f2c9dfdf0b1e0d762a8132df8176f`. Consumer chỉ cài archive này pass 25/25 EditMode.
- ADB chưa thấy thiết bị. Các ca input, Gallery/Share và profile trên Android thật vẫn để mở, cùng ma trận đầy đủ ở Editor và kiểm tương thích Unity 6000.0.
- Trên Editor 6000.4.12f1, cửa sổ Access rộng 440 điểm ở DPI 150% ghi Required Taps từ 3 thành 4 qua SliderInt. Undo khôi phục 3 và Redo đặt lại 4. Preview Performance rộng 1080 điểm phản hồi khi Initial HUD đổi sang Detailed. Screenshot Window báo cần Play Mode ở Edit Mode và đổi bố cục từ cột ở 440 điểm sang hàng ở 900 điểm. Dùng config tạm trong phiên Editor để kiểm binding.
- Consumer ThunderPunch riêng trên Unity 6000.4.12f1 pass 4/4 PlayMode, gồm System Info reflow 1280×720 → 393×852, HUD, gallery Cheats và khả năng chạm tới nút Screenshot. ReportSetupTests pass 35/35 EditMode. Lưu XML, log và ảnh System Info trong thư mục review `.dreamy/visual-review/runtime/thunderpunch-ui-next`.
- Cài đặt Unity 6000.0.58f2 được liệt kê trong Hub nhưng thiếu Unity.exe ở đường dẫn cài đặt. Lượt tương thích chưa chạy.
- Settings tham khảo cách nhóm setting và preview vị trí của SRDebugger. Bản trước khi chuyển sang kích thước cố định dùng sidebar phẳng, header nhận diện riêng, control native và Game View preview có tám vị trí trigger. Kiểm Dark skin, DPI 150%, 760 và 440 điểm, chọn Bottom right bằng điều hướng bàn phím rồi Undo/Redo. Ảnh cửa sổ Unity trong thư mục review. Reports vẫn dùng IMGUIContainer. Lượt ReportSetupTests sau khi sửa pass 35/35 EditMode.

- Settings cố định 500 × 460 điểm đã kiểm trên Unity 6000.4.12f1, Dark skin, DPI 150%. Settings, Cheats và Reports mở chung một cửa sổ. Xác nhận sáu tab, năm control thường dùng trong General, cấu hình của project và header đã bỏ logo. Chọn vị trí trigger trong Layout qua bàn phím, Undo rồi Redo. ReportSetupTests pass 35/35 EditMode. Ảnh General, Layout và XML nằm trong thư mục review `.dreamy/visual-review/runtime/thunderpunch-ui-next`.

### Nghiệm thu QA nội bộ trên Windows

| Ca kiểm | Kết quả | Bằng chứng trong thư mục review |
| --- | --- | --- |
| Screenshot Window trong Play Mode | Mở khóa, ẩn và khôi phục gameplay Canvas, xuất PNG 2550 × 1411 và hiện preview trong cửa sổ | `screenshot-window-probe-pass.txt`, `screenshot-window-fixture.png` |
| Clean consumer trên Unity 6000.4.12f1 | EditMode 180/180, PlayMode 117/117 với OpenGL Core | `phase7-private-preview/archive-EditMode.xml`, `phase7-private-preview/archive-PlayMode.xml` |
| Windows x64 Development | Tự khởi tạo debugger, mở khóa bằng PIN rồi mở Console. Build có startup payload. | `phase7-private-preview/windows/Development/` |
| Windows x64 Release mặc định | Build và Player chạy thành công, không chứa startup payload và không tạo debugger runtime. | `phase7-private-preview/windows/Release/` |

Các kết quả trên áp dụng cho checkout ThunderPunch tại `26001ae` cùng thay đổi local của đợt UI. Màu header sidebar và feedback chụp ảnh đã khớp mã tạo prefab. Đối chiếu hai prefab xác nhận chỉ đổi giá trị màu, giữ nguyên GUID, fileID và binding. Lượt PlayMode với Direct3D 11 gặp lỗi thiết bị đồ họa; lượt OpenGL Core trên clean consumer chạy hết bộ kiểm thử. Ca riêng của Screenshot Window và hai Windows Player dùng Direct3D 11.

Các mục còn mở gồm Light skin, ma trận DPI, baseline Profiler, Unity 6000.0, thiết bị Android/iOS và quyền phân phối các phần kế thừa trong `Runtime/Imported`. ADB chưa thấy thiết bị và thư mục Unity 6000.0 trong Hub thiếu `Unity.exe`.

Quick Start đã import qua Package Manager API trên clean consumer. Kết quả gồm 13 file C# và `link.xml`. Archive QA nội bộ cuối cùng có SHA-256 `62067c7ec2a27d1760ada7e226730b59793b704a5d1214843ad72239f7374e1a`. Đối chiếu từng tệp với archive chạy test xác nhận chỉ `README.md` và `CHANGELOG.md` khác nội dung. Lưu archive và kết quả đối chiếu tại `phase7-private-preview/qa-internal/`, log import tại `phase7-private-preview/documented-preview/quick-start-import.log`.

Sau nghiệm thu, ổ C còn khoảng 4,7 MB. Dừng các lượt Unity mới trên máy này để tránh kết quả sai do lỗi ghi file. Action tạo demo scene trong Settings vẫn cần sửa nhãn và đồng bộ câu hướng dẫn tap với cấu hình mặc định. Kiểm quyền phân phối trước khi chuẩn bị archive Asset Store.

Palette mận/lavender đã chạy trên Unity 6000.4.12f1. ReworkTests 8/8 EditMode, WorkspaceUiTests và ScreenshotModeTests 63/63 PlayMode trên OpenGL Core. Ảnh Unity của drawer, Console, Cheats, System Info, Screenshot và Bug Report ở thư mục `plum-runtime/`. Bộ ảnh trước khi đổi palette nằm ở `phase6-rendered-final/`. Các kết quả trên kiểm palette và hành vi hiện tại. Đối chiếu bố cục theo concept mới của từng tab vẫn đang mở.

### Runtime shell and Console revision

- [x] Use neutral dark gray surfaces with a muted blue selection and primary action.
- [x] Keep the sliding navigation and the circular logo with transparent outer background.
- [x] Give Console a search row without its redundant Filter label, tighter toolbar spacing, and padded list/detail panes with a thin divider.
- [ ] Review the remaining tabs against their concepts after approving Shell and Console.

The logo cutout was generated from the supplied logo and replaces Wordmark.png with its existing Unity GUID. Generated cutouts can introduce small differences in artwork. Runtime rendering and interaction are checked using WorkspaceUiTests in the isolated consumer.

### Hierarchy and remaining Runtime tabs

- Hierarchy allocates 34% of a wide workspace to the object tree, bounded by existing minimum pane widths. Tree and Inspector use distinct neutral surfaces. Long object titles wrap and shrink within the header.
- Cheats uses a shorter toolbar with a single row in short landscape workspaces and stacked search/filters in portrait.
- Performance uses a HUD dropdown below the frame-time line graph and three live metrics. This supersedes the earlier wrapping-button layout.
- System Info uses neutral section surfaces with consistent internal padding and its existing two-column to single-column reflow.
- Screenshot gives more width to capture settings, with a separate preview pane from 680 UI units. The capture and restore footer stays reachable in portrait and short landscape.
- Bug Report gives more width to the form, with history alongside it from 680 UI units and below it on narrower screens.

Verification uses the Runtime fixtures in WorkspaceUiTests, SceneInspectionUiTests, ScreenshotModeTests and VisualThemeTests. The new Performance regression checks control bounds after 320x568, 852x393 and 393x852 transitions. Generated hierarchy renders use the existing world-space fixture and are recorded separately from physical device evidence.

The clean Runtime regression run passed 118/118 PlayMode on Unity 6000.4.12f1 with OpenGL Core. The first run included an imported Quick Start registering extra cheat controls, which interfered with five isolated registry tests. Moving that task-owned sample out of the consumer restored fixture isolation. Hierarchy fixture images cover 390x844, 844x390, 768x1024, 1024x768, 1280x720 and 1920x1080. Runtime tab images are stored in remaining-tabs-final. A final WorkspaceUiTests run and screenshots in remaining-tabs-review verify the compact header logo width after the 320px Performance review.

### Concept fidelity correction

The canonical references are the seven images under docs/debugger/thunderpunch-ui-redesign/runtime-tabs. Earlier responsive and palette passes did not complete visual acceptance against those references. Functional test results remain valid for the recorded input revisions, and do not close concept fidelity.

| Tab | Reference structure | Current correction |
| --- | --- | --- |
| Console | Search/filter and log list beside selected log detail | Existing split remains. Full toolbar/detail typography comparison remains open. |
| Hierarchy | Tree and Inspector with object identity and component sections | Existing two-pane/Back routing retained. Object breadcrumb and component spacing comparison remain open. |
| Cheats | Flat resource rows with balance, amount and action | Resource cards now lay out as full-width rows with separators, stacking fields in portrait. |
| Performance | Three live metrics, frame-time line plot, HUD dropdown | Added real FPS/frame-time/allocated-memory summary, line rendering and HUD dropdown. Chart height adapts to the viewport. |
| System Info | Two columns of grouped read-only fields | Added read-only value surfaces, retaining one-column reflow and full text wrapping. |
| Screenshot | Compact preset selector, delay/actions and adjacent capture preview | Added preset dropdown and retained separate hide/restore controls and responsive preview. |
| Bug Report | New report form and selectable saved-report list | Added saved report rows with status and direct selection, retaining sending/export/deletion behavior. |

Latest user overrides are neutral Unity-like dark gray, muted blue selection, the transparent supplied logo, and portrait/landscape adaptation. The concept screenshots' example data and yellow focus color are superseded by these overrides. The graph uses actual buffered frame samples and allocated memory is labeled explicitly.

The concept-layout-review regression run passed 118/118 PlayMode after the structural corrections. Real screenshots are in concept-layout-review, including Cheats rows, the Performance summary/line graph/HUD dropdown, screenshot preset and saved report list. Typography and Console/Hierarchy detail composition remain explicit visual acceptance items. Device input is still unverified.

### Phone Simulator polish · 2026-11-28

- [x] Keep FPS, frame time and allocated MB in three equal-width columns on narrow phones.
- [x] Constrain graph height in short landscape workspaces so the HUD selector remains reachable.
- [x] Use the shared sliced button surface and chevron sprite for HUD and capture-preset dropdowns. Remove the text arrow and default white check box. Use direct palette colors for selection.
- [x] Replace System Info and Console Copy labels with compact, code-drawn copy icons.
- [x] Reduce Screenshot secondary controls to 40 UI units. Shorten Restore and Manual labels, trim section headings and remove the long platform hint from the main layout.
- [x] Remove the Icons8 credit from the redesigned System tab footer. Preserve third-party notices accompanying legacy source/assets.
- [x] Add horizontal safe-area gutters to the main workspace without counting the open sidebar inset twice. Fill the gutters with the debugger background.
- [x] Inspect current iOS Notch Device Small in Simulator at 1080x2338 and 2338x1080, including open HUD menus and Screenshot controls. Check the debugger CanvasScaler at ConstantPixelSize, factor 3.5, and preserve the game's scaler.

Evidence is under `.dreamy/visual-review/runtime/thunderpunch-ui-next/`. Full regression `phone-polish-accepted.xml` passed 118/118. After the landscape safe-area/graph correction, `phone-safearea-final.xml` passed 86/86 relevant PlayMode tests. After the gutter background change, `phone-surface-final.xml` passed 62/62 shell, theme and workspace tests. These receipts are sequential revisions, not a combined test count. Targeted diff whitespace checks passed with CRLF recognized.

Simulator images use the `simulator-final-` prefix. The sandbox's loading-screen Canvas was temporarily hidden for inspection because it covers the debugger at sorting order 1000. Its enabled state and portrait orientation were restored after QA. No scene asset was saved. Physical Android/iOS touch, native Gallery/Share and device performance acceptance remain open, as do the broader Console/Hierarchy concept checks above.


### Console and Hierarchy layout revision · 2026-12-01

- [x] Console search, Collapse and Clear share a fixed-height action row. Severity counts occupy a separate Info / Warn / Error row. The legacy flexible spacer is disabled so search retains usable width on phones.
- [x] Copy remains an icon-only action. Inspect has its own visible label, icon state and separate rectangle. Copy preserves the full message/trace. Context navigation selects the logged object.
- [x] Hierarchy shows the selected object's parent path below its name, with existing component foldouts and typed fields retained. Tag/Layer and the scroll viewport move below the breadcrumb.
- [x] Short landscape places Objects/Back beside the identity header, recovering one row of vertical space. Portrait keeps the separate Back row.
- [x] The closed sidebar's sorting canvas is hidden, preventing rail contents from appearing in landscape safe-area gutters. Opening and closing retain the existing animation and input routing.
- [x] Inspect actual iOS Notch Device Small Simulator renders in portrait and landscape. Preserve ConstantPixelSize factor 3.5. Exercise filter input, selected-log Copy, Inspect navigation and draft discard. Keep game data unchanged by draft discard.

Fresh verification on Unity 6000.4.12f1 / uGUI 2.0.0: `console-hierarchy-release-review.xml` passes 65/65 PlayMode tests across WorkspaceUiTests, SceneInspectionUiTests and VisualThemeTests. This includes the new search minimum-width/non-overlap, breadcrumb and visible Inspect-label checks, plus context navigation, responsive panes, draft conflicts, Undo/Redo, relock and drawer behavior. The focused context check also passed 1/1 before the final sidebar correction. No compile errors were returned by the Editor Console. Targeted CRLF-aware diff checks pass.

Artifacts remain outside Assets and Git under `.dreamy/visual-review/runtime/thunderpunch-ui-next/`: `console-phone-landscape-final.png`, `hierarchy-phone-portrait-final.png`, `hierarchy-phone-landscape-final.png`, and the test XML/log above. Console split-pane fixtures are in `console-hierarchy-release-review/`; Hierarchy world-space fixtures are under the task TEMP directory and are separate from Simulator evidence. QA-only logs use the `[UI QA]` prefix. The loading Canvas is temporarily hidden during review; Play Mode is stopped without saving a scene afterward. Simulator focus and access expiry produced some intermediate stale/empty captures; these are excluded from acceptance.

The selected-log detail now has a separate 16-unit heading above the monospaced body. The full message and trace remain scrollable and available to Copy, including content longer than the heading area. Final verification and images for this addition are recorded below. Still open: the same-fixture drawer/state screenshot matrix and physical mobile keyboard/touch checks. These remaining items do not inherit a pass from functional regression.

Final title revision: `console-hierarchy-complete.xml` passes 65/65. The last correction fixes Console Back to 80x44 UI units rather than stretching across short landscape; its focused context/reflow/search checks pass 3/3 in `console-final-actions.xml`. Final Simulator renders are `console-heading-phone-portrait-final.png`, `console-heading-phone-landscape-final.png`, `hierarchy-phone-portrait-complete.png` and `hierarchy-phone-landscape-complete.png`. The visual-review run `7002a233-b5a1-4122-adaa-d7a9ff96beca` is finalized with source-bound Console and Hierarchy portrait images. Editor is back in Edit Mode after restoring the temporary loading-Canvas change. No scene was saved.

Observed repair note: the legacy Console filter-bar Spacer had flexibleWidth 1000, reducing the input to 5.91 UI units in a 933.50-unit container. It is now disabled; the regression asserts at least 100 units of search width and no overlap with Collapse. The toolkit lessons-record command failed with `Cannot read properties of undefined (reading 'localeCompare')`; the observation JSON is retained in the ignored review directory, and no lesson is marked verified.


### Phase 3 layout and responsive review · 2026-12-01

- [x] Cheats uses a full resource row from 720 UI units, two rows from 480, and a stacked portrait layout below that. Balance, Amount and Action rectangles are separated; single-role controls stretch directly to their slot.
- [x] Category dropdown and group foldouts use chevron sprites. The shared dropdown helper handles both existing Text arrows and Image arrows. The Pinned label and numeric result badge fit the phone toolbar.
- [x] System Info presents Build, Device, Display and Graphics first. Unity data joins Build and System/Battery data joins Device only in presentation. Remaining Runtime, Features and Graphics Features sections stay available, collapsed initially. Original report categories and private-field exclusion are unchanged.
- [x] Each System Info heading toggles its rows independently of Copy. Empty values display an em dash in the UI and copied text; refresh hides stale rows while reusing row instances.
- [x] System Info limits narrow workspaces to one column even when all sections are collapsed. Wider workspaces permit two columns. The dimension callback reads the updated root width rather than the not-yet-rebuilt child width.
- [x] Inspect iOS Notch Device Small Simulator at 1080x2338 and 2338x1080, including the category menu, hidden-tab orientation changes, System Info foldouts and Performance mode selection. Actual Cheats renders use the sandbox's registered cards; no Grant or unlock action was executed.
- [x] Switch HUD through FpsOnly, Compact, Detailed and Off and inspect the live overlay with the debugger panel closed. Restore the original Off setting afterward. This does not close physical-device gesture, game-input passthrough or device-performance acceptance.

Verification uses the current canonical local package, Unity 6000.4.12f1 and uGUI 2.0.0. Sequential receipts in `.dreamy/visual-review/runtime/thunderpunch-ui-next/` are `phase3-layout.xml` (75/75), `phase3-final.xml` (65/65, including Screenshot shared-dropdown coverage), `phase3-accepted.xml` (63/63), and `phase3-chevron.xml` (1/1). These counts describe successive revisions and must not be added together.

The final slot correction passes 41/41 WorkspaceUiTests in `phase3-slot-final.xml`. Final narrow/wide reflow, collapsed-group privacy/copy/missing-value behavior and resource geometry pass 3/3 in `phase3-responsive-final.xml`. The preceding `phase3-complete.xml` had 2/3 passes because the two-column workspace retained the old column count; the final receipt follows the root-width correction. Targeted CRLF-aware diff checks pass and the Editor Console returned no compilation errors.

Observed failures are retained for reproducibility: after changing orientation while Cheats was hidden, Coins had a 156.57-unit Amount slot but a stale 433.71-unit child control. Direct stretching fixes the mismatch; Simulator verification then measured both Coins and Gems at slot=control=156.57. Earlier, the result counter wrapped across three lines on the phone. Collapsed System Info groups could also form two columns in portrait until an explicit width threshold was applied. The new regression checks measure the bound children, not only their parent slots. The toolkit lessons-record command remains affected by the previously recorded localeCompare error; observations are retained locally without marking a lesson verified.

Final Simulator images are `phase3-cheats-portrait-verified.png`, `phase3-cheats-landscape-verified.png`, and `phase3-system-portrait-verified.png`; live HUD examples use the `phase3-live-hud-` prefix. The final visual-review run is `312011cc-29d3-4685-996f-784320a810f1`. Images and logs stay outside Assets and Git. The temporary loading-Canvas override is restored, orientation returns to portrait, and Play Mode is stopped without saving a scene.

Next layout slice: Phase 4 Screenshot preview/storage and Bug Report empty/pending/error/success states. Keep physical Gallery/Share, delivery against a real endpoint, the complete screenshot-state matrix and device performance open until separately verified.

### Phase 4 Screenshot and Bug Report review - 2026-12-01

- [x] Screenshot keeps a visible empty preview before capture. After capture it binds the existing bounded preview texture and shows PNG dimensions, View and Again. Preview height follows aspect ratio within 120-220 UI units.
- [x] Export feedback uses the status line and preserves image metadata. Save/Share remain capability-dependent and require a capture. Storage actions share a 40-unit row; Delete all retains confirmation, cancellation and existing owned-file restrictions.
- [x] Saved report rows separate the message from delivery status. Sending updates without rebuilding the report array. Local, Pending, Sending, Failed and Sent use the existing destination/delivery authority. Empty history hides irrelevant navigation and saved-report actions. The selected summary no longer repeats the row message.
- [x] Add regression coverage for empty/captured preview binding through portrait and short-landscape transitions, live report states and empty actions. Report fixtures use fake controls; no report is sent to an external endpoint.
- [ ] Recheck this revision in the phone Simulator after the main Editor recovers. Physical Gallery/Share, real endpoint delivery and the full state-by-orientation screenshot matrix remain open.

Sequential PlayMode receipts: `phase4-report-states.xml` passed 1/1; `phase4-capture.xml` passed 26/26; `phase4-accepted.xml` passed 27/27 on Unity 6000.4.12f1 with OpenGL Core. The final selected-summary cleanup passes 3/3 in `phase4-report-final.xml`. The subsequent preview-minimum correction passes 2/2 in `phase4-preview-final.xml`. Do not add these counts together. Relevant CRLF-aware diff checks pass.

Verification degraded for the main Editor: the first broad run hit an explicit native Image allocation out-of-memory failure. The main Editor then stopped responding to MCP and remains on its busy window. It has not been forcibly closed, and no scene has been saved. Subsequent isolated-consumer runs at a smaller Game View completed successfully. A new capture-layout test initially timed out because the batch Game View was not being repainted; using the existing capture-test repaint/player-loop pattern produced the 27/27 receipt. These facts do not establish a device-performance baseline.

Actual rendered fixtures are under `phase4-accepted/` and `phase4-report-final/` in the ignored review directory. Screenshot preview content is synthetic test imagery, not product artwork. Portrait preview/storage and Bug Report portrait/landscape states are inspected separately from Simulator evidence. Short-landscape captures scrolled to storage do not prove all preview states are visible simultaneously. No generated artwork is needed for this slice.

Observed visual correction: the empty preview initially remained 190 units high even with preferredHeight=112 because the prefab retained minHeight=190. The controller now updates both minimum and preferred height. The regression measures the rendered rectangle, including hidden-tab/reflow transitions.

Final source-bound visual review: `3597c06a-0eca-4d53-907e-952e0a9fef25`, with inspected empty/captured portrait previews and sent-portrait/failed-landscape report fixtures. Implementation and isolated checks for this slice are complete; phone Simulator acceptance remains blocked by the busy main Editor. No test consumer is running in the background.
