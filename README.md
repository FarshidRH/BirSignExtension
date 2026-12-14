<div dir="rtl">


# اکستنشن‌های بیرساین (BirSign Extensions)

اکستنشن‌های بیرساین مجموعه‌ای از کتابخانه‌های تخصصی در بستر ‪.NET‬ هستند که فرآیند یکپارچه‌سازی سامانه‌های مختلف با سرویس Single Sign-On بیرساین را ساده و استاندارد می‌سازند.  
این ابزارها با هدف کاهش پیچیدگی‌های پیکربندی OIDC و افزایش سرعت توسعه طراحی شده‌اند تا تیم‌های فنی بتوانند بدون درگیری با جزئیات پروتکل، احراز هویت امن و متمرکز را در نرم‌افزارهای خود فعال کنند.

این مجموعه برای انواع پروژه‌ها شامل برنامه‌های وب، سرویس‌ها، نرم‌افزارهای سازمانی و میکروسرویس‌ها قابل استفاده است و امکان توسعه‌پذیری کامل را نیز فراهم می‌نماید.

## 📦 پکیج‌های منتشر شده در NuGet

نسخه‌های مختلف اکستنشن برای فریم‌ورک‌های ‪.NET‬ به صورت پکیج‌های جداگانه ارائه شده‌اند:

- **‪.NET Framework Extension:‬**  
  [https://www.nuget.org/packages/MapIdeaHub.BirSign.NetFrameworkExtension](https://www.nuget.org/packages/MapIdeaHub.BirSign.NetFrameworkExtension)

- **‪.NET Core Extension: ‬**  
  [https://www.nuget.org/packages/MapIdeaHub.BirSign.NetCoreExtension](https://www.nuget.org/packages/MapIdeaHub.BirSign.NetCoreExtension)

## 🧪 پروژه‌های نمونه (Sample Projects)

برای مشاهده‌ی نحوه‌ی پیاده‌سازی عملی این اکستنشن‌ها، پروژه‌های نمونه زیر در مخزن قرار گرفته‌اند:

| نام پروژه                     | توضیحات                                               | مسیر در مخزن |
|-------------------------------|--------------------------------------------------------|---------------|
| ASP.NET MVC (.Net Framework) | نمونه‌ای از اتصال برنامه MVC کلاسیک به بیرساین | [samples/MvcNetFramework](https://github.com/FarshidRH/BirSignExtension/tree/main/samples/MvcNetFramework) |
| ASP.NET MVC (.Net Core)      | نمونه‌ای از اتصال پروژه MVC Core به بیرساین          | [samples/MvcNetCore](https://github.com/FarshidRH/BirSignExtension/tree/main/samples/MvcNetCore) |

## 🔔 وب‌هوک‌های بیرساین

ارسال‌کنندهٔ بیرساین رویدادهای چارت سازمانی را با `POST` و بدنهٔ JSON ارسال می‌کند. در پروتکل فعلی **نیازی به Secret یا امضای HMAC نیست**؛ مکانیزم آزمایشی امضا پیش از انتشار از کد Extension حذف شده است.

- APIهای قبلی `AddBirSignAuthentication` و `UseBirSignAuthentication` و تنظیمات احراز هویت OIDC **بدون تغییر باقی مانده‌اند**.
- `WebhookMiddleware`، `WebhookStartupFilter` و `WebhookOwinMiddleware` همان امضاهای سازندهٔ نسخهٔ اصلی را دارند و نیازی به به‌روزرسانی کد سامانه‌های متصل نیست.
- هدر `X-BirSign-Event-Id` و فیلد `EventId` در JSON برای شناسایی رویداد حفظ شده‌اند. تحویل به روش *at-least-once* است؛ دریافت‌کننده باید پردازش رویداد تکراری را مدیریت کند.
- به دلیل نبود احراز اصالت Webhook در سطح برنامه، دسترسی مسیر دریافت را در Reverse Proxy یا فایروال به فرستنده‌های مجاز محدود کنید.
- `BirSign:ClientSecret` مربوط به OIDC و API مدیریت است و **باید همچنان پیکربندی شود**؛ ارتباطی با Webhook ندارد.

برای جزئیات به [راهنمای Webhooks در Wiki](https://github.com/FarshidRH/BirSignExtension/wiki/Webhooks) مراجعه کنید.

## 🚀 راهنمای نصب و استفاده
برای راه‌اندازی سریع و استفاده از اکستنشن‌های بیرساین، به مستندات موجود در [ویکی پروژه (Wiki)](https://github.com/FarshidRH/BirSignExtension/wiki) مراجعه کنید. این مستندات شامل راهنمای گام‌به‌گام نصب، پیکربندی و نمونه‌های کد برای راه‌اندازی سریع است.

## 📄 لایسنس

این پروژه تحت لایسنس **MIT** منتشر شده است. برای مطالعه جزئیات، فایل LICENSE را مشاهده کنید.

</div>


## OrganizationType in chart API / webhooks (6.0.3)

DepartmentApiDto.OrganizationType is nullable
MapIdeaHub.BirSign.SharedKernel.Enums.OrganizationType? with numeric wire values:
Organization=0, Deputy=1, Department=2, Section=3, Management=4 (added in 6.1.1).
The API response, nested Children, DepartmentCreated and
DepartmentUpdated webhooks now carry the field after the BirSign server
is upgraded. Older extension versions ignore this new JSON property.
Updated extensions running against an older server see null (not 0):
do not silently interpret missing values as Organization.

Both ASP.NET Core and .NET Framework consumers use the same SharedKernel
DTO; upgrade SharedKernel and your applicable extension package to 6.1.1 for Management support.
## Appointment workplace (additive Chart contract)

An appointment's DepartmentId and PositionId continue to define formal organizational membership and authorization. WorkDepartmentId (nullable Guid) and WorkDepartmentTitle are optional, descriptive alternate workplace fields. Null means no explicit alternate location, or a legacy server. The effective workplace for an appointment with no explicit alternative is DepartmentId. Never infer a new formal position, role, claim, reporting relationship or device authorization solely from these fields.

DepartmentTreeApiDto.WorkDepartmentAssignments is a separate optional projection, not part of UserPositions or ActiveAssignments. Null/missing means unavailable or not requested; an empty array means a supported projection with no matches. Consumers must not clear their persisted workplace relations merely because a legacy server omits this property. Existing webhook event types and constructors remain unchanged. Reconcile using appointment Id, retain simultaneous valid relationships, and make writes idempotent by EventId. A full sync is needed to recover missing or out-of-order events; do not assume every older server supports workplace routing.

These DTO additions are compatible with older JSON payloads. Actual server availability and opt-in routing depend on the BirSign server release; this SDK change alone does not enable them.

### Compatibility verification
The final local WebhookProtocolTests run (2026-11-30) passed all 20 checks, including old JSON payloads, optional workplace fields, absent versus empty hosted projection, unchanged constructor signatures and EventId handling. Run `dotnet run --project tests/WebhookProtocolTests/WebhookProtocolTests.csproj -f net11.0` before publishing. The server migration and software opt-in are required for workplace-specific routing; the extension does not alter existing consumer authorization.

## مدیریت افزایشی نقش‌ها (SDK 6.1.0)

متدهای AddRolesAsync و GetSoftwareRolesAsync در IdsService مشترک هر دو اکستنشن اضافه شده‌اند. برای ثبت نقش‌های جدید بدون حذف نقش‌های قبلی از AddRolesAsync استفاده کنید؛ SendRolesAsync همچنان همگام‌سازی کامل و بالقوه حذف‌کننده است. برای نمونه کد، Scope، صفحه‌بندی و مدیریت خطا، [راهنمای مدیریت نقش‌ها](docs/software-role-catalogue.md) و [Wiki](https://github.com/FarshidRH/BirSignExtension/wiki/Management-APIs) را بخوانید.

## پشتیبانی از .NET 11 و به‌روزرسانی امنیتی (6.1.0)

پکیج NetCoreExtension برای net8.0، net9.0، net10.0 و net11.0 خروجی اختصاصی دارد. .NET Framework 4.8 و SharedKernel مبتنی بر netstandard2.0 بدون تغییر Target Framework باقی مانده‌اند. برای ساخت تمام Targetها از SDK 11 استفاده کنید؛ برای اجرای تست‌ها Runtimeهای 10 و 11 لازم‌اند. نسخه 6.1.0 وابستگی‌های System.Text.Json، Microsoft.Bcl.Cryptography و System.Security.Cryptography.Pkcs را به نسخه‌های اصلاح‌شده ارتقا می‌دهد. Runtime میزبان برنامه را نیز با آخرین وصله امنیتی به‌روز نگه دارید؛ ارتقای NuGet جایگزین ارتقای Runtime نیست.
