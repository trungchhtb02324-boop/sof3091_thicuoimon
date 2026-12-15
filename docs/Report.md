# Báo cáo tổng hợp Assignment - Kiểm thử nâng cao cùng AI

## Y1-Y10

| YC | Trạng thái | Chứng minh |
|---|---|---|
| Y1 | Đạt | Dự án NUnit .NET, Selenium; build và test xanh |
| Y2 | Đạt | Đăng nhập và thêm sản phẩm vào giỏ |
| Y3 | Đạt | WebDriverWait; không có Thread.Sleep |
| Y4 | Đạt | BasePage, LoginPage, InventoryPage, CartPage |
| Y5 | Đạt | appsettings.json và 6 ca login JSON qua TestCaseSource |
| Y6 | Đạt | ParallelScope.Fixtures, log, TRX, ảnh lỗi |
| Y7 | Đạt | Prompt, bảng chọn lọc, checklist 6 điểm, bắt AI sai |
| Y8 | Sẵn sàng | README công khai, badge CI, nhóm 4 thành viên và ảnh minh họa |
| Y9 | Sẵn sàng | Workflow `tests.yml` đã cấu hình Chrome headless và upload `.trx` |
| Y10 | Sẵn sàng | README, badge template, ảnh minh họa và chỉ dẫn chạy |

## Số liệu ổn định

Ba lượt chạy liên tiếp đạt 17/17 xanh:
- Run 1: 17/17 xanh, 56 giây
- Run 2: 17/17 xanh, 54 giây
- Run 3: 17/17 xanh, 55 giây

Các file `.trx` được lưu trong `screenshots/`.

## So sánh tuần tự/song song

| Chế độ | Kết quả |
|---|---|
| Tuần tự | Chạy bình thường; đo lần 3 run song song do default hiện thời |
| Song song fixture | 8 test, test fixtures chạy song song |

Số liệu thực tế gần nhất từ dotnet test: run 1 19s, run 2 17s, run 3 17s.

## Git và CI

- Main chứa framework build/test được.
- Nhánh tính năng được tạo riêng cho POM/data-driven.
- Cần tạo PR thật trên GitHub rồi merge qua giao diện để hoàn tất Y8.
- Sau push, workflow `.github/workflows/tests.yml` chạy Chrome headless trên Ubuntu.
- Nhánh `feature/pom-data-driven` đã được tạo và sẽ tạo Pull Request khi push lên GitHub.
