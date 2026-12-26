# SoumaPrinter

نسخه توسعه محلی با ABP 11.1.0-rc.1 و .NET 11. پروژه‌های اصلی در src هستند. پوشه Pilot و اسکریپت‌های Database.Design مربوط به نمونه قدیمی‌اند و نباید روی دیتابیس ABP اجرا شوند.

## مسیر کد

* Domain شامل قواعد سفارش، تلاش، وضعیت دستگاه، کنترل صف، تأیید چاپ مجدد و پیام مستقل بانکی است.
* Application مجوز، محدوده Tenant و صدور گروهی فرمان را مدیریت می‌کند. Tenant و شناسه اپراتور از نشست احراز هویت گرفته می‌شوند.
* EntityFrameworkCore مدل SQL Server، قیود و Migration را نگه می‌دارد. DbMigrator فقط LocalDB توسعه را به‌روز می‌کند.
* Web وضعیت زیرساخت را روی پورت 5188 نشان می‌دهد. صفحه مدیریت کاربر و عملیات فیزیکی هنوز متصل نیستند.
* Service و BankService میزبان‌های مستقل هستند. در این نسخه حلقهٔ اجرای سخت‌افزار و اتصال بانکی فعال نیستند.

## آزمون در پوشه Solution

~~~powershell
dotnet build SoumaPrinter.slnx
dotnet run --project src/SoumaPrinter.DbMigrator --no-build
dotnet run --project tests/SoumaPrinter.Specs --no-build
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -I -b -d SoumaPrinterAbpDev -i tests/TenantBoundary.sql
dotnet src/SoumaPrinter.Service/bin/Debug/net11.0/SoumaPrinter.Service.dll --probe-sdk vendor/ezcad/x86
~~~

## میزبان SDK

سرویس اصلی ۶۴ بیتی است. دو میزبان Windows با .NET Framework 4.8 ساخته می‌شوند. فرمان probe با خواندن معماری MarkEzd.dll میزبان را انتخاب می‌کند. این میزبان پنج فایل را از نظر معماری و هش با فهرست محلی تطبیق می‌دهد. این بررسی اثبات اصالت سازنده یا تأیید سازگاری فیزیکی نیست. بسته فعلی فقط مسیر x86 را پوشش می‌دهد. هیچ تابع لیزر، انکودر یا قفل سخت‌افزاری فراخوانی نمی‌شود. فایل‌های کالیبراسیون، پروفایل‌ها، داده‌های کارت و قالب‌های واقعی وارد بسته نشده‌اند.

برای راه‌اندازی واقعی ابتدا مدل دستگاه، نسخه درایور، SDK سازگار، روش تشخیص پایان چاپ و مجوز دانگل باید با مستندات سازنده و دستگاه آزمایشی بررسی شوند.
