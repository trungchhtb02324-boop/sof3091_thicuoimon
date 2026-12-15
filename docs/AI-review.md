# Kiểm soát đầu ra AI

## Prompt sinh test case
```text
Sinh 10 test case chức năng đăng nhập cho https://www.saucedemo.com/.
Mỗi test gồm: tiền điều kiện, bước, dữ liệu, kết quả mong đợi.
Chỉ dùng tài khoản công khai của trang. Không tạo mật khẩu bí mật.
Phân loại normal, edge, error.
```

## Bảng chọn lọc
| Đầu ra AI | Quyết định | Lý do |
|---|---|---|
| Đăng nhập `standard_user` thành công | GIỮ | Ca thường, nghiệp vụ hợp lệ |
| Đăng nhập `locked_out_user` và chờ thông báo khóa | GIỮ | Ca lỗi đáng kiểm tra |
| Sai username/sai password | GIỮ | Ca lỗi phổ biến |
| `performance_glitch_user` thành công | GIỮ | Ca biên kiểm tra độ trễ |
| `visual_user` thành công | GIỮ | Ca biên, trang sản phẩm vẫn hợp lệ |
| Kiểm tra thanh xuân/stock của API không tồn tại | BỎ | Ngoài phạm vi UI trang công khai |
| Đổi mật khẩu qua trang profile | BỎ | Trang không có tính năng này |
| Đăng nhập bằng tài khoản admin | BỎ | Không có tài khoản admin công khai |
| Tự gửi email sau khi đăng nhập | SỬA | Không thuộc luồng; đổi thành xác nhận chuyển trang |
| Dùng XPath dài `/html/body/...` | SỬA | Dùng `id` hoặc `data-test` |

## Prompt sinh Page Object
```text
Tạo LoginPage kế thừa BasePage trong NUnit/Selenium .NET.
Locator private đặt trong class; thao tác nhập và click dùng WebDriverWait.
Không dùng Thread.Sleep, XPath dài hoặc Assert trong Page.
```

## Checklist thẩm định 6 điểm
1. Tên class và namespace khớp framework.
2. Locator dùng `id` hoặc `data-test`.
3. Chờ phần tử bằng `WebDriverWait`, không sleep.
4. Page chỉ thao tác UI, không chứa Assert.
5. Mã build được bằng .NET.
6. Test thực chạy được với trang production sau khi đối chiếu DOM.

## Bằng chứng AI trả lời sai
AI từng đề xuất locator giả `By.XPath("//button[contains(text(),'Login')]")` khi trang sử dụng `#login-button`, và Assert `"Welcome"` nhưng tiêu đề thực là `"Products"`.
- Sai ở đâu: locator không ổn định; Assert không đúng nghiệp vụ.
- Phát hiện: mở DevTools đối chiếu DOM và chạy test.
- Sửa: dùng `By.Id("login-button")`; Assert bằng dữ liệu JSON và tiêu đề `Products`.

AI cũng từng đề xuất `Thread.Sleep(5000)`.
- Sai ở đâu: chờ cứng làm test chậm và kém ổn định.
- Phát hiện: tìm chuỗi `Thread.Sleep` trong toàn bộ repo.
- Sửa: dùng `WebDriverWait` trong `BasePage`.

## Prompt đề 10
```text
Sinh test case Selenium .NET cho SauceDemo:
- users: standard_user, performance_glitch_user
- actions: Login, Sort, AddToCart, Checkout
- mỗi case có ExpectedMaxSeconds
- dùng Page Object, TestCaseSource, WebDriverWait và Stopwatch
- không Thread.Sleep, XPath dài hoặc selector giả
```

## Thẩm định `Tests/AI_Generated_Draft.cs`
| Lỗi AI nhận diện | Hiện trạng ban đầu | Sửa chuẩn |
|---|---|---|
| `Thread.Sleep(5000)` | Chờ cứng | Không dùng sleep; `WebDriverWait` trong `BasePage` |
| XPath/Button text giả | Locator phụ thuộc text dài | Sửa locator trong `LoginPage` thành `id="login-button"` |
| Assert `"Welcome"` | Không tồn tại trên trang | Assert tiêu đề `"Products"` |
| Không kiểm tra timeout cấu hình | Hardcode timeout | Đọc `TimeoutSeconds` từ `appsettings.json` |
| Không qua POM | Thao tác trực tiếp trong test | Gọi `LoginPage`, `InventoryPage`, `CartPage`, `CheckoutPage` |

## Tiêu chí nộp bài
- Chạy build và test thành công trên máy local.
- Chạy đủ ba lượt và lưu ba báo cáo `.trx`.
- Kiểm tra GitHub Actions sau khi push.
- Gắn link repository công khai vào README.
