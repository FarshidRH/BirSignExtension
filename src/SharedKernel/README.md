Shared Kernel for BirSign

## Supported frameworks

Targets .NET Standard 2.0, so it can be used from:

- .NET Framework 4.6.1 and later (4.7.2 or later recommended)
- .NET Core 2.0, .NET 5 and later

This package holds the DTOs, constants and helpers shared by the
`MapIdeaHub.BirSign.NetCoreExtension` and `MapIdeaHub.BirSign.NetFrameworkExtension` packages.

## مدیریت افزایشی نقش‌ها (SDK 6.1.0)

متدهای AddRolesAsync و GetSoftwareRolesAsync در IdsService مشترک هر دو اکستنشن اضافه شده‌اند. برای ثبت نقش‌های جدید بدون حذف نقش‌های قبلی از AddRolesAsync استفاده کنید؛ SendRolesAsync همچنان همگام‌سازی کامل و بالقوه حذف‌کننده است. برای نمونه کد، Scope، صفحه‌بندی و مدیریت خطا، [راهنمای مدیریت نقش‌ها](https://github.com/FarshidRH/BirSignExtension/blob/main/docs/software-role-catalogue.md) و [Wiki](https://github.com/FarshidRH/BirSignExtension/wiki/Management-APIs) را بخوانید.
