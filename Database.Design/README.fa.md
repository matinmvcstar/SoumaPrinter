# طراحی پایگاه داده SoumaPrinter

نسخه اولیه مستقل از ABP برای آزمون قواعد صف. این اسکریپت‌ها برای اجرای مستقیم روی دیتابیس ABP یا محیط بانک مناسب نیستند. تا تعیین مرز Tenant، این طرح مرجع موقت است. هیچ حساب واقعی ایجاد نشده است.

## نقش جدول‌ها

### استقرار و دسترسی (15)

- `Deployment`
- `Banks`
- `Regions`
- `Branches`
- `Users`
- `Roles`
- `Permissions`
- `UserRoles`
- `RolePermissions`
- `UserBanks`
- `SecurityPolicies`
- `PasswordHistory`
- `Sessions`
- `AccessRules`
- `AuditLogs`

### قالب و فرم (8)

- `CardTypes`
- `RequestTypes`
- `Priorities`
- `CardModels`
- `UserModels`
- `EzCadJobs`
- `FormVersions`
- `FormFields`

### تجهیزات و مجوز (11)

- `Clients`
- `Printers`
- `PrinterBranches`
- `PrinterModels`
- `Licenses`
- `LicenseEvents`
- `PrinterStatus`
- `PrinterCommands`
- `PrinterEvents`
- `SoftwarePackages`
- `Deployments`

### ورودی و قرارداد بانکی (5)

- `DataSources`
- `ApiContracts`
- `FieldMappings`
- `ImportRuns`
- `PrintBatches`

### صف و تاریخچه (11)

- `PrintOrders`
- `PrintOrderData`
- `PrintAttempts`
- `PrintStatusHistory`
- `PrintTransfers`
- `ReprintRequests`
- `OperatorReviews`
- `ErrorCatalog`
- `ErrorLogs`
- `BankOutbox`
- `ApiTransactions`

### نمایش و گزارش (4)

- `StatusLabels`
- `ReportDefinitions`
- `ReportArchive`
- `StockMovements`

## ارتباط‌های اصلی

```mermaid
erDiagram
 Banks ||--o{ Regions : contains
 Regions ||--o{ Branches : contains
 Banks ||--o{ CardModels : owns
 CardModels ||--o{ EzCadJobs : versions
 CardModels ||--o{ FormVersions : versions
 Banks ||--o{ DataSources : owns
 DataSources ||--o{ ApiContracts : versions
 DataSources ||--o{ PrintBatches : imports
 PrintBatches o|--o{ PrintOrders : groups
 Branches ||--o{ PrintOrders : receives
 PrintOrders ||--o| PrintOrderData : encrypted
 PrintOrders ||--o{ PrintAttempts : attempts
 PrintOrders ||--o{ PrintStatusHistory : timeline
 PrintOrders ||--o| BankOutbox : delivery
 Clients ||--o| Printers : controls
 Printers ||--o{ PrintAttempts : executes
 Printers ||--o{ PrinterCommands : receives
 Printers ||--o| PrinterStatus : reports
```

## آزمون در محیط جداگانه

روی SQL Server یک دیتابیس خالی اختصاصی بسازید. از همین پوشه در PowerShell اجرا کنید. فایل‌های ساخت فقط یک بار و به ترتیب شماره اجرا می‌شوند. اجرای مجدد ۰۰۱ روی دیتابیس دارای جدول متوقف می‌شود. در صورت شکست یک مرحله، همان مرحله و مراحل بعد را بعد از رفع خطا اجرا کنید.

```powershell
foreach ($file in '001.sql','002.sql','003.sql','004.sql','005.sql','Verify.sql') {
  sqlcmd -S '(localdb)\MSSQLLocalDB' -d SoumaPrinterDB -E -I -b -f 65001 -i $file
  if ($LASTEXITCODE) { throw $file }
}
```

آزمون فقط برای نصب خالی است. تراکنش داده‌های نمونه را برمی‌گرداند. شماره‌های Identity مصرف می‌شوند. زمان محلی بر مبنای ایران است. InsertDate و InsertTime شمسی و زمان محلی ثبت هستند. CreatedUtc برای ترتیب و محاسبات زمانی است.

## قرارداد اجرا

۱. سرویس با هویت دیتابیسی ثبت‌شده، RestartDevice را اجرا می‌کند. BootId دوره قبلی باطل می‌شود. سفارش نیمه‌کاره وضعیت ۸ می‌گیرد و شروع خودکار انجام نمی‌شود.

۲. سرویس پس از بررسی واقعی مجوز و سخت‌افزار، Heartbeat را می‌فرستد. QueueControl برای هر دستگاه با GroupKey مشترک فراخوانی می‌شود. عامل دستگاه PendingControls و سپس ApplyControl را به ترتیب شناسه پردازش می‌کند. Stop جلوی رزرو بعدی را می‌گیرد.

۳. ClaimNext یک کارت را به ترتیب اولویت رزرو می‌کند. در این نسخه مهلت از آغاز تلاش در دیتابیس شروع می‌شود. RecordStep مراحل و نتیجه را ثبت می‌کند. CheckTimeout باید از حلقه‌ای مستقل فراخوانی شود. پایان مهلت مجوز تکرار خودکار نیست.

۴. تأیید چاپ در صورت نیاز بانک در همان تراکنش یک پیام BankOutbox می‌سازد. سرویس بانک باید از DeliveryKey برای ارسال یکتا و استعلام نتیجه استفاده کند.

## مرز پیاده‌سازی

این اسکریپت‌ها ساختار داده، نمونه کنترل صف و تست SQL هستند. اتصال EF Core، هویت واقعی، حفاظت کلیدها، تأیید سخت‌افزار، پردازش بانکی، تأیید چاپ مجدد و بررسی اپراتور نیاز به پیاده‌سازی سرویس دارند. جدول اطلاعات کارت فقط داده رمز شده می‌پذیرد از نظر قرارداد برنامه؛ نوع باینری به‌تنهایی رمزنگاری را تضمین نمی‌کند. Track 2 و CVV2 نباید در داده پویا یا لاگ ذخیره شوند. مجوزهای SQL اولیه محدودند. گزارش تجمیعی اولیه تفکیک Tenant ندارد و نباید دسترسی کاربران بانک به آن داده شود.

## بازنگری برای ABP

ابتدا نوع ABP و ماژول‌های نصب‌شده و مرز Tenant مشخص شود. جدول‌های عضویت، مجوز، ممیزی و مدیریت مستأجر مطابق مدل موجود بازاستفاده شوند. سوابق عملیاتی چاپ مستقل بمانند. کلیدهای یکتا و خارجی در تمام مسیرها از سفارش تا دستگاه و آرشیو باید دامنه Tenant را رعایت کنند. رویه‌های SQL، گزارش‌ها و سرویس‌های پس‌زمینه باید محدوده مجاز را از هویت معتبر دریافت کنند. پیش از پذیرش، رزرو و مشاهده داده Tenant دیگر با شناسه‌های مشابه آزمون منفی شود.
