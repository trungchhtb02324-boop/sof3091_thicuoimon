# SauceDemo Selenium Automation (.NET)

[![Tests](https://github.com/OWNER/REPO/actions/workflows/tests.yml/badge.svg)](https://github.com/OWNER/REPO/actions/workflows/tests.yml)

Framework kiểm thử tự động với .NET 10, NUnit, Selenium WebDriver và Page Object Model.

## Công nghệ
- .NET 10 / NUnit
- Selenium WebDriver và Selenium.Support
- Chrome headless
- GitHub Actions
- JSON cấu hình và dữ liệu test

## Cấu trúc
```text
asm2/
└── SauceDemo.Automation/
    ├── Configuration/
    ├── Pages/
    ├── TestData/
    ├── Tests/
    ├── appsettings.json
    └── screenshots/
```

    ## Nhóm 4 thành viên
    1. Thành viên 1 — POM và Page Objects
    2. Thành viên 2 — Luồng checkout và chờ tường minh
    3. Thành viên 3 — Data-driven JSON và báo cáo
    4. Thành viên 4 — GitHub Actions, Git/PR và tài liệu

    Cập nhật tên và tài khoản GitHub của từng thành viên trước khi nộp.

## Yêu cầu
- .NET 10 SDK
- Google Chrome
- Windows hoặc Linux

## Chạy kiểm thử
```powershell
cd asm2/SauceDemo.Automation
dotnet restore
dotnet build
dotnet test --logger "trx;LogFileName=TestResults.trx"
```

Báo cáo nằm tại `TestResults/TestResults.trx`. Để chạy Chrome visible, đổi `Headless` trong `appsettings.json` thành `false`.

## Kết quả
- Có fixture riêng cho `standard_user` và `performance_glitch_user`
- Có ít nhất 7 ca data-driven hiệu năng kết hợp Login, Sort, AddToCart và Checkout
- Không sử dụng `Thread.Sleep`; mọi chờ động dùng `WebDriverWait`
- Test chạy song song theo fixture nhờ `ParallelScope.Fixtures`
- Khi test rớt, framework tự chụp ảnh màn hình

## Chính sách AI
Không chấp nhận đầu ra AI mặc định. Prompt, bảng GIỮ/BỎ/SỬA và checklist thẩm định nằm trong `docs/AI-review.md`.

## Ảnh minh họa
![Trang đăng nhập](SauceDemo.Automation/screenshots/open-saucedemo.png)

![Đăng nhập và giỏ hàng](SauceDemo.Automation/screenshots/login-and-cart.png)
