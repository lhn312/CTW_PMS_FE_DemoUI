# MÔ TẢ LUỒNG CHỨC NĂNG: NHẬT KÝ VẬN HÀNH

## I. Luồng tổng quát

**Người thực hiện:** Công nhân trực ca, Trưởng ca, Nhân viên Hóa nghiệm.  
Luồng thực hiện:  
**Đăng nhập → Hệ thống xác định nhà máy → Chọn menu Nhật ký vận hành → Chọn Biểu mẫu nhật ký vận hành → Mở nhật ký ngày hiện tại → Chọn mốc giờ → Cập nhật chỉ số trong ca → Cập nhật chỉ số cuối ca → Trưởng ca chốt ca → Xem lịch sử cập nhật.**

Dữ liệu nhật ký được lấy từ ba nguồn:

- **Nhập tay:** Người dùng trực tiếp nhập dữ liệu.
- **SCADA:** Hệ thống tự động lấy dữ liệu theo cấu hình của chỉ số.
- **Jartest:** Kết quả Jartest được đồng bộ vào chỉ số tương ứng.

Người có quyền được phép chỉnh sửa dữ liệu SCADA. Khi chỉnh sửa, hệ thống phải giữ nguyên giá trị SCADA gốc và lưu đầy đủ lịch sử thay đổi.  
Sau khi Trưởng ca **chốt ca**, toàn bộ dữ liệu của ca được khóa và chỉ có thể chỉnh sửa khi ca được mở lại.

---

# II. Luồng xử lý chi tiết

## Bước 1. Mở màn hình Nhật ký vận hành

*Người thực hiện: Công nhân trực ca, Trưởng ca, Nhân viên Hóa nghiệm*  
**Hình 1 – Màn hình Nhật ký vận hành**

Sau khi đăng nhập, hệ thống tự động xác định nhà máy từ tài khoản của người dùng và hiển thị các biểu mẫu đang được áp dụng tại nhà máy, ví dụ:

- Nhật ký vận hành Cụm 1.
- Nhật ký vận hành Cụm 3-4.
- Nhật ký Ép bùn.
- Nhật ký Chất lượng nước.

Khi người dùng chọn biểu mẫu, hệ thống:

- Xác định `FormTemplate` đang được chọn.
- Mở nhật ký của ngày hiện tại.
- Xác định ca trực hiện tại.
- Kiểm tra quyền truy cập hoặc phân công trực ca của người dùng.
- Tải cấu hình biểu mẫu.
- Tải danh sách chỉ số đã được cấu hình trong biểu mẫu.
- Tải dữ liệu nhật ký đã lưu trong ngày.
- Tự động khởi tạo nhật ký khi phát sinh dữ liệu lần đầu nếu chưa tồn tại.

Màn hình gồm:

- Bảng ghi chỉ số theo giờ.
- Khu vực chỉ số cuối ca.
- Nút **Cập nhật** tại từng mốc giờ.
- Nút **Cập nhật cuối ca**.
- Nút **Lịch sử cập nhật**.
- Nút **Chốt ca**.

---

## Bước 2. Cập nhật chỉ số trong ca

*Người thực hiện: Công nhân trực ca, Nhân viên Hóa nghiệm*  
**Hình 2 – Trang ghi chỉ số trong ca**

Khi người dùng chọn **Cập nhật** tại một mốc giờ, hệ thống mở trang nhập chỉ số của mốc giờ đó.

### 2.1. Load cấu hình biểu mẫu

Trang nhập liệu không khai báo cố định các chỉ số trong chương trình.  
Hệ thống lấy toàn bộ cấu hình chỉ số từ **biểu mẫu đang được sử dụng** theo luồng:

```text
FormTemplate
    ↓
FormField
    ↓
Field
    ↓
FieldGroup
```

Trong đó:

- `FormTemplate`: xác định biểu mẫu nhật ký đang mở.
- `FormField`: xác định các chỉ số đã được cấu hình trong biểu mẫu.
- `Field`: chứa thông tin chi tiết của từng chỉ số.
- `FieldGroup`: xác định nhóm hiển thị của chỉ số.

Đối với trang nhập chỉ số trong ca, hệ thống chỉ lấy các `Field` thuộc phạm vi nhập trong ca.  
Các chỉ số được sắp xếp theo cấu hình `DisplayOrder`.

Từ cấu hình `Field`, hệ thống lấy các thông tin cần thiết để sinh giao diện, ví dụ:

- Tên chỉ số.
- Nhóm chỉ số.
- Đơn vị.
- Kiểu dữ liệu.
- Số chữ số thập phân.
- Trạng thái bắt buộc nhập, nếu có.
- SCADA Tag được liên kết, nếu có.
- Thứ tự hiển thị.
- Các cấu hình nghiệp vụ liên quan.

Frontend sử dụng các thông tin này để **sinh form nhập liệu động**, thay vì hard-code từng ô nhập liệu.

Ví dụ:

```text
Theo dõi máy bơm
    Máy 1
    Máy 2
    Máy 3
    Máy 4

Chất lượng nước
    Clo dư
    Độ pH
    Liều lượng PAC
```

Các nhóm và chỉ số trên được hiển thị dựa trên cấu hình biểu mẫu.

### 2.2. Load dữ liệu tại mốc giờ

Sau khi tải cấu hình biểu mẫu, hệ thống xác định:

- Ngày nhật ký.
- Ca trực.
- `RecordTime` đang được chọn.

Sau đó tải giá trị đã có của từng `Field` tại mốc giờ tương ứng.

Luồng tổng quát:

```text
FormTemplateId
    ↓
Lấy FormField
    ↓
Lấy Field + FieldGroup
    ↓
Lọc các Field nhập trong ca
    ↓
Sắp xếp theo DisplayOrder
    ↓
Lấy giá trị theo FieldId + RecordTime
    ↓
Ghép cấu hình và dữ liệu
    ↓
Render form nhập liệu
```

Nếu chưa có dữ liệu tại mốc giờ đó, hệ thống vẫn hiển thị đầy đủ cấu trúc biểu mẫu với giá trị trống hoặc dữ liệu nguồn tương ứng.

### 2.3. Hiển thị theo nguồn dữ liệu

Các chỉ số được phân biệt theo nguồn:

- **Nhập tay:** Hiển thị badge **Nhập tay**, cho phép nhập hoặc cập nhật dữ liệu.
- **SCADA:** Hiển thị badge **SCADA** và giá trị lấy từ hệ thống SCADA.
- **Jartest:** Hiển thị badge **Jartest** và giá trị được đồng bộ từ kết quả Jartest.

Nếu giá trị SCADA đã bị chỉnh sửa, hệ thống hiển thị thêm badge **Đã chỉnh sửa**.

Người dùng có thể:

- Nhập hoặc cập nhật các chỉ số nhập tay.
- Chỉnh sửa chỉ số SCADA nếu có quyền.
- Xem lịch sử chỉnh sửa của từng chỉ số SCADA.
- Xem nguồn phiếu Jartest đối với dữ liệu được đồng bộ từ Jartest.

Khi nhấn **Lưu**, hệ thống:

- Kiểm tra dữ liệu hợp lệ.
- Lưu các giá trị thay đổi.
- Ghi nhận lịch sử nếu có thay đổi.
- Cập nhật lại màn hình nhật ký.

---

## Bước 3. Chỉnh sửa chỉ số SCADA

*Người thực hiện: Công nhân trực ca, Nhân viên Hóa nghiệm có quyền*

Khi người dùng nhấn **Chỉnh sửa** tại một chỉ số SCADA, hệ thống mở trang chỉnh sửa.

Trang hiển thị:

- Giá trị SCADA gốc.
- Giá trị hiện tại.
- Giá trị mới.

**Hình 3 – Trang xác nhận chỉnh sửa chỉ số SCADA**

Sau khi người dùng xác nhận, hệ thống:

- Kiểm tra dữ liệu hợp lệ.
- Lưu giá trị mới.
- Giữ nguyên giá trị SCADA gốc.
- Ghi lại lịch sử chỉnh sửa.
- Đánh dấu chỉ số là **Đã chỉnh sửa**.

---

## Bước 4. Xem lịch sử chỉnh sửa chỉ số SCADA

*Người thực hiện: Công nhân trực ca, Trưởng ca, Nhân viên Hóa nghiệm, Quản lý nhà máy*

Khi chọn biểu tượng **Lịch sử** tại một chỉ số SCADA, hệ thống hiển thị lịch sử chỉnh sửa riêng của chỉ số đó theo dạng timeline.  
**Hình 4 – Trang lịch sử chỉnh sửa chỉ số SCADA**

Mỗi lần chỉnh sửa gồm:

- Thời gian chỉnh sửa.
- Người chỉnh sửa.
- Giá trị trước khi chỉnh sửa.
- Giá trị sau khi chỉnh sửa.
- Giá trị SCADA gốc.
- Lý do chỉnh sửa.

---

## Bước 5. Cập nhật chỉ số cuối ca

*Người thực hiện: Công nhân trực ca, Nhân viên Hóa nghiệm*

Khi chọn **Cập nhật cuối ca**, hệ thống mở trang nhập tương tự trang nhập chỉ số trong ca.

Hệ thống vẫn tải cấu hình theo:

```text
FormTemplate
    ↓
FormField
    ↓
Field
    ↓
FieldGroup
```

Tuy nhiên, chỉ lấy các chỉ số có:

```text
FieldScope = Shift
```

Frontend tiếp tục sinh form động theo cấu hình của biểu mẫu.

Các chỉ số cuối ca có thể bao gồm:

- Chỉ số nhập tay.
- Chỉ số SCADA cuối ca.
- Chỉ số tính toán, nếu có.

Đối với chỉ số SCADA, người dùng có quyền được phép chỉnh sửa. Hệ thống giữ nguyên giá trị SCADA gốc và lưu lịch sử tương tự chỉ số trong ca.  
Sau khi lưu, hệ thống cập nhật dữ liệu cuối ca và ghi nhận lịch sử thay đổi.

---

## Bước 6. Chốt ca

*Người thực hiện: Trưởng ca*

Sau khi hoàn tất nhập dữ liệu, Trưởng ca chọn **Chốt ca**.

Hệ thống mở trang nhập:

- Diễn biến trong ca.
- Nội dung bàn giao cho ca sau.

Sau khi xác nhận, hệ thống:

- Lưu thông tin chốt ca.
- Ghi nhận người chốt.
- Ghi nhận thời gian chốt.
- Chuyển trạng thái ca sang **Đã chốt**.
- Khóa toàn bộ dữ liệu của ca.

Sau khi ca đã chốt:

- Không cho phép cập nhật chỉ số trong ca.
- Không cho phép cập nhật chỉ số cuối ca.
- Không cho phép chỉnh sửa dữ liệu SCADA.

Dữ liệu chỉ được chỉnh sửa trở lại sau khi người có thẩm quyền thực hiện **Mở lại ca**.

---

## Bước 7. Xem lịch sử cập nhật nhật ký

*Người thực hiện: Công nhân trực ca, Trưởng ca, Nhân viên Hóa nghiệm, Quản lý nhà máy*

Khi chọn **Lịch sử cập nhật**, hệ thống hiển thị toàn bộ quá trình cập nhật nhật ký theo dạng timeline, từ lúc bắt đầu ghi dữ liệu đến khi chốt ca.  
**Hình 6 – Trang Lịch sử cập nhật nhật ký**

Mỗi mốc thời gian tương ứng với một lần cập nhật của người dùng hoặc hệ thống, ví dụ:

- Hệ thống ghi dữ liệu SCADA lúc 06:00.
- Nguyễn Văn A nhập dữ liệu lúc 06:05.
- Nguyễn Văn A chỉnh sửa hai chỉ số SCADA lúc 06:18.
- Hệ thống đồng bộ Jartest lúc 10:30.
- Trưởng ca chốt ca lúc 13:55.

Khi mở rộng một mốc thời gian, hệ thống hiển thị:

- Các chỉ số đã thay đổi.
- Giá trị cũ.
- Giá trị mới.
- Giá trị SCADA gốc, nếu có.
- Lý do chỉnh sửa.
- Người thực hiện.
- Thời gian thực hiện.

Đối với sự kiện chốt ca, hệ thống hiển thị:

- Người chốt.
- Thời gian chốt.
- Diễn biến trong ca.
- Nội dung bàn giao.

Màn hình lịch sử chỉ phục vụ **tra cứu và kiểm tra dữ liệu (audit)**, không cho phép chỉnh sửa.

---

## III. Nguyên tắc hiển thị biểu mẫu nhập liệu

Giao diện nhập liệu phải được xây dựng theo nguyên tắc **biểu mẫu động**.  
Không hard-code các nhóm hoặc chỉ số cụ thể trong giao diện.

Luồng sinh giao diện:

```text
FormTemplate
    ↓
FormField
    ↓
Field
    ↓
FieldGroup
    ↓
Ghép dữ liệu OperationLog theo RecordTime
    ↓
Render giao diện
```

Do đó, khi quản trị viên:

- Thêm chỉ số vào biểu mẫu.
- Xóa chỉ số khỏi biểu mẫu.
- Đổi nhóm chỉ số.
- Thay đổi thứ tự hiển thị.
- Thay đổi đơn vị hoặc kiểu dữ liệu.

thì giao diện nhập nhật ký phải tự động thay đổi theo cấu hình mà không cần sửa code giao diện.

Đây là nguyên tắc chính để đảm bảo chức năng **Nhật ký vận hành sử dụng biểu mẫu động**.
