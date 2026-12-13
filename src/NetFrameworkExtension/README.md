.Net Framework Extension for BirSign

## Supported frameworks

- .NET Framework 4.8

Built on OWIN (`Microsoft.Owin.Security.OpenIdConnect`). Pushed Authorization Requests (PAR)
are performed by the package, so the authorization request never carries anything but
`client_id` and `request_uri`.

Requires the `MapIdeaHub.BirSign.SharedKernel` package, which is installed automatically.

For ASP.NET Core projects use `MapIdeaHub.BirSign.NetCoreExtension` instead.

## مدیریت افزایشی نقش‌ها (SDK 6.1.0)

متدهای AddRolesAsync و GetSoftwareRolesAsync در IdsService مشترک هر دو اکستنشن اضافه شده‌اند. برای ثبت نقش‌های جدید بدون حذف نقش‌های قبلی از AddRolesAsync استفاده کنید؛ SendRolesAsync همچنان همگام‌سازی کامل و بالقوه حذف‌کننده است. برای نمونه کد، Scope، صفحه‌بندی و مدیریت خطا، [راهنمای مدیریت نقش‌ها](https://github.com/FarshidRH/BirSignExtension/blob/main/docs/software-role-catalogue.md) و [Wiki](https://github.com/FarshidRH/BirSignExtension/wiki/Management-APIs) را بخوانید.
