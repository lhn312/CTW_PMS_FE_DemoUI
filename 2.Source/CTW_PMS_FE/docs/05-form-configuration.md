MÔ TẢ LUỒNG CHỨC NĂNG: CẤU HÌNH BIỂU MẪU
2.1. Quản lý SCADA Tag
Người thực hiện: Quản trị viên (Admin)
Bước 1 – Xem danh sách SCADA Tag
Người dùng mở menu Quản lý biểu mẫu → SCADA Tag.
Danh sách SCADA Tag được đồng bộ từ API của nhà máy. Phân hệ Nhà máy không quản lý trực tiếp SCADA Tag mà chỉ sử dụng dữ liệu này để cấu hình cho các chỉ số.
Tại màn hình danh sách, người dùng có thể:
Xem danh sách SCADA Tag.
Tìm kiếm theo mã, tên hoặc TagKey.
Xem thông tin chi tiết của Tag.
Trong giai đoạn xây dựng giao diện bằng Blazor + Mock Data, chỉ cần xây dựng giao diện mẫu danh sách SCADA Tag để mô phỏng dữ liệu được trả về từ API.
Hình 2.3 – Màn hình danh sách SCADA Tag


2.2. Quản lý nhóm chỉ số
Người thực hiện: Quản trị viên (Admin)
Bước 1 – Xem danh sách nhóm chỉ số
Người dùng mở menu Quản lý biểu mẫu → Nhóm chỉ số.
Hệ thống cho phép:
Tìm theo mã hoặc tên nhóm.
Thêm nhóm chỉ số.
Xem hoặc cập nhật nhóm chỉ số.
Hình 2.1 – Màn hình danh mục nhóm chỉ số
Bước 2 – Thêm hoặc cập nhật nhóm chỉ số
Người dùng khai báo:
Mã nhóm.
Tên nhóm.
Mô tả.
Thứ tự hiển thị.
Trạng thái sử dụng.
Khi chọn Lưu, hệ thống kiểm tra:
Mã và tên nhóm không được để trống.
Mã nhóm không được trùng.
Thứ tự hiển thị phải hợp lệ.
Nếu dữ liệu hợp lệ, hệ thống thêm mới hoặc cập nhật và quay về màn hình danh sách.
Hình 2.2 – Trang chi tiết nhóm chỉ số

2.3. Quản lý danh mục chỉ số
Người thực hiện: Quản trị viên (Admin)
Bước 1 – Xem danh mục chỉ số
Người dùng mở menu Quản lý biểu mẫu → Danh mục chỉ số.
Hệ thống cho phép:
Tìm theo mã hoặc tên chỉ số.
Lọc theo nhóm chỉ số.
Lọc theo loại Trong ca/Cuối ca.
Thêm mới chỉ số.
Xem hoặc cập nhật chỉ số.
Hình 2.5 – Màn hình danh mục chỉ số
Bước 2 – Thêm hoặc cập nhật chỉ số
Người dùng chọn Thêm chỉ số hoặc Xem/Sửa, sau đó khai báo:
Mã chỉ số.
Tên chỉ số.
Nhóm chỉ số.
Đơn vị tính.
Kiểu dữ liệu.
Số chữ số thập phân.
Loại chỉ số: Trong ca hoặc Cuối ca.
SCADA Tag (không bắt buộc).
Trạng thái sử dụng.
Tại trường SCADA Tag, người dùng có thể tìm kiếm và chọn một Tag từ danh sách SCADA Tag đã được đồng bộ từ API của nhà máy.
Hệ thống không yêu cầu người dùng chọn nguồn dữ liệu Thủ công hay SCADA mà tự động xác định dựa trên cấu hình:
Có gắn SCADA Tag: dữ liệu của chỉ số được lấy từ SCADA.
Không gắn SCADA Tag: chỉ số được nhập thủ công khi ghi nhật ký vận hành.
Sau khi chọn Lưu, hệ thống kiểm tra dữ liệu và thực hiện thêm mới hoặc cập nhật chỉ số.
Hình 2.6 – Trang chi tiết chỉ số
Hình 2.7 – Dropdown lựa chọn SCADA Tag

2.4. Cấu hình biểu mẫu
Người thực hiện: Quản trị viên (Admin)
Bước 1 – Xem danh sách biểu mẫu
Người dùng mở menu Quản lý biểu mẫu → Cấu hình biểu mẫu.
Hệ thống hiển thị các biểu mẫu thuộc nhà máy đang chọn. Người dùng có thể:
Tìm theo mã hoặc tên biểu mẫu.
Thêm biểu mẫu.
Xem hoặc cập nhật.
Kích hoạt hoặc ngừng sử dụng.
Hình 2.8 – Màn hình danh sách biểu mẫu
Bước 2 – Thêm hoặc cập nhật biểu mẫu
Người dùng chọn:
Thêm biểu mẫu: Hệ thống mở biểu mẫu trống và lấy nhà máy từ màn hình danh sách.
Xem/Sửa: Hệ thống tải thông tin biểu mẫu và danh sách chỉ số đã được cấu hình.
Sau khi hoàn tất, người dùng chọn Lưu biểu mẫu.
Hình 2.9 – Trang chi tiết cấu hình biểu mẫu
Bước 3 – Khai báo thông tin chung
Người dùng nhập:
Mã biểu mẫu.
Tên biểu mẫu.
Mô tả.
Thứ tự hiển thị trên menu.
Trạng thái sử dụng.
Nhà máy được lấy từ màn hình danh sách và không được thay đổi tại trang chi tiết.
Ví dụ:
Nhà máy: Nhà máy 1.
Mã biểu mẫu: BM001.
Tên biểu mẫu: Nhật ký vận hành Cụm 1.
Mô tả: Ghi nhận các chỉ số vận hành của Cụm 1 theo giờ và cuối ca.
Thứ tự hiển thị: 1.
Trạng thái: Đang sử dụng.
Bước 4 – Thêm chỉ số trong ca
Tại khu vực Chỉ số trong ca, người dùng tìm theo mã hoặc tên chỉ số.
Hệ thống chỉ hiển thị các chỉ số được cấu hình loại Trong ca.
Người dùng có thể:
Chọn một hoặc nhiều chỉ số.
Loại bỏ từng chỉ số đã chọn.
Xóa toàn bộ danh sách đã chọn.
Sắp xếp thứ tự hiển thị của các chỉ số.
Nguồn dữ liệu của từng chỉ số đã được xác định từ cấu hình chỉ số nên không cần cấu hình lại tại biểu mẫu.
Hình 2.10 – Chọn chỉ số trong ca từ danh mục
Bước 5 – Thêm chỉ số cuối ca
Tại khu vực Chỉ số cuối ca, người dùng tìm theo mã hoặc tên chỉ số.
Hệ thống chỉ hiển thị các chỉ số được cấu hình loại Cuối ca.
Người dùng có thể:
Chọn một hoặc nhiều chỉ số.
Loại bỏ từng chỉ số đã chọn.
Xóa toàn bộ danh sách đã chọn.
Sắp xếp thứ tự hiển thị của các chỉ số.
Tương tự chỉ số trong ca, nguồn dữ liệu được xác định từ cấu hình của chỉ số và không cần chọn lại Thủ công/SCADA tại biểu mẫu.
Hình 2.11 – Chọn chỉ số cuối ca từ danh mục(Tương tự chỉ số trong ca)


