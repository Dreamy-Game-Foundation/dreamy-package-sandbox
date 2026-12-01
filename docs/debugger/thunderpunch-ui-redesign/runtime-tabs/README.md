# ThunderPunch Debugger · Bảy tab Runtime

Bảy concept dùng cùng sidebar trượt, vị trí header và bảng màu graphite. Ảnh là trạng thái landscape khi sidebar mở. Khi vùng nội dung hẹp, dùng drawer phủ, danh sách một cột và màn chi tiết có Back. Dùng kích thước logic và các ca responsive trong [kế hoạch triển khai](../../../plans/THUNDERPUNCH_DEBUGGER_UI_REDESIGN.md).

| Tab | Concept | Cách dựng trong Unity |
| --- | --- | --- |
| Console | [Xem ảnh](console.png) | Toolbar tìm và lọc, danh sách log tái sử dụng hàng, tối đa hai pane. Detail mở stack trace có cuộn và Copy. Chỉ bật Open in Scene khi log có object context hợp lệ. Giữ Clear và Latest theo kích thước toolbar. |
| Hierarchy | [Xem ảnh](hierarchy.png) | Hai ScrollRect cho cây và Inspector. Dùng hàng component có disclosure, glyph và tên. Khi sang một pane, giữ object, bộ lọc và vị trí cuộn. Các field Active và Transform tuân theo quyền chỉnh hiện có. |
| Cheats | [Xem ảnh](cheats.png) | Kết hợp input typed, filter và nhóm ghim. Ở màn dọc, chuyển balance lên dòng dưới tên và giữ amount cùng action trong tầm chạm. Các cheat minh họa chỉ có mặt khi host đăng ký chúng. |
| Performance | [Xem ảnh](performance.png) | Đọc FPS, frame time và bộ nhớ từ nguồn hiện có. Dùng graphic lịch sử sẵn có và gắn nhãn đúng loại bộ nhớ. Dropdown chứa đủ mode hiện hành, gồm FPS Only. Thang thời gian trong ảnh là ví dụ, trục thật lấy từ cửa sổ mẫu. |
| System Info | [Xem ảnh](system-info.png) | Nhóm thông tin build, thiết bị, hiển thị và đồ họa. Render nhãn và giá trị bằng text chỉ đọc, với dòng xuống hàng cho đường dẫn hoặc dữ liệu dài. |
| Screenshot | [Xem ảnh](screenshot.png) | Preset và delay phục vụ Capture. Hide UI có control và restore riêng. Last capture dùng thumbnail sau khi chụp, với Save/Share/Open folder theo khả năng platform. Giữ mục storage và cài đặt shutter có thể mở. |
| Bug Report | [Xem ảnh](bug-report.png) | Hình minh họa mode Local Only với form và danh sách report đã lưu. Direct QA dùng trạng thái đích, hành động gửi và retry từ flow đã có. Tách phản hồi lưu cục bộ và xác nhận gửi. |

Các hình được tạo bằng [ImageGen tích hợp](prompts.md) từ concept Hierarchy trước đó. Glyph và dữ liệu trong ảnh minh họa ý nghĩa. Dùng [bộ icon thật](../icons/manifest.json) và token trong kế hoạch khi dựng prefab.

## Icon component của Hierarchy

**Trong Unity Editor**, lấy ảnh ngay từ Editor theo type bằng `EditorGUIUtility.ObjectContent(null, componentType).image`. Khi cần tra một icon có tên cụ thể, dùng `EditorGUIUtility.IconContent("Transform Icon").image`. Dùng [gallery của jasursadikov](https://github.com/jasursadikov/unity-editor-icons/tree/5121759b629773775c2b03f7ba4c55fee9481c2b) để tra tên. Các API nằm trong UnityEditor và trả về texture hiện có trong phiên Editor. [Unity ObjectContent](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/EditorGUIUtility.ObjectContent.html), [Unity IconContent](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/EditorGUIUtility.IconContent.html).

**Trong Runtime Player và gói phân phối**, dùng sprite có nguồn và quyền phân phối rõ. Gallery tự mô tả ảnh lấy từ tài nguyên Editor. Script của repo nạp texture từ asset bundle Editor rồi ghi ra PNG. Tại commit đã kiểm, GitHub không báo license và cây repo không có tệp LICENSE, COPYING hoặc NOTICE. Chưa có căn cứ dùng các PNG đó làm tài sản phân phối. [Mã xuất ảnh của gallery](https://github.com/jasursadikov/unity-editor-icons/blob/5121759b629773775c2b03f7ba4c55fee9481c2b/Assets/IconsMiner.cs).

Runtime dùng override `DebuggerConfiguration.HierarchyComponentIcons` theo tên C# đầy đủ, ví dụ `UnityEngine.Camera`, rồi fallback theo `InspectorComponentCatalog` và các sprite đã được duyệt cho bản phát hành. Với type tùy chỉnh dùng icon script hoặc glyph generic. Có thể dùng biểu tượng trục cho Transform, video cho Camera, sóng âm cho Audio Listener và khối viền cho Collider. Giữ tên component bên cạnh icon để phân biệt khi màu hoặc glyph gần nhau.

**Kiểm tra trên Unity 6000.4.12f1.** Scratch batchmode exit 0, marker `THUNDERPUNCH_NATIVE_ICON_SMOKE_PASS`. Type lookup trả icon riêng cho Transform, Camera, AudioListener, AudioSource, BoxCollider, Rigidbody và Canvas. MonoBehaviour trả default asset icon. Lookup theo tên cho Transform, Camera và AudioListener cũng thành công, nhận biến thể `d_` trong phiên được thử. Kiểm tra này gọi API Editor và không serialize texture vào package. Bảy layout vẫn ở giai đoạn concept.
