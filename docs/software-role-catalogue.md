## مدیریت افزایشی نقش‌های نرم‌افزار (SDK 6.1.0)

از نسخه 6.1.0 (در حال آماده‌سازی انتشار)، هر دو اکستنشن .NET و .NET Framework از طریق `IdsService` در SharedKernel به دو API جدید دسترسی دارند. سرور بیرساین باید شامل تغییرات کامیت `98e89aa9` یا جدیدتر باشد. همان Client Credentials و Scope قبلی `send_roles_to_ids_scope` لازم است؛ کلاینت باید به نرم‌افزار خودش در بیرساین متصل باشد.

| متد | کاربرد |
| --- | --- |
| `AddRolesAsync` | افزودن نقش‌های خصوصی جدید بدون حذف یا ویرایش نقش‌ها و Claimهای موجود |
| `GetSoftwareRolesAsync` | خواندن کاتالوگ نقش‌های همان نرم‌افزار با جستجو و صفحه‌بندی |
| `SendRolesAsync` | همگام‌سازی کامل نقش‌ها و Claimها؛ موارد ارسال‌نشده ممکن است حذف شوند |

### افزودن نقش‌های جدید

```csharp
using MapIdeaHub.BirSign.SharedKernel.Dtos;
// idsService: نمونه پیکربندی‌شده IdsService
var result = await idsService.AddRolesAsync(new AddSoftwareRolesRequest
{
    Roles = new List<NewSoftwareRole>
    {
        new NewSoftwareRole
        {
            SourcePrimaryKey = "inventory-reviewer",
            Name = "InventoryReviewer",
            Description = "بررسی موجودی انبار",
        }
    }
});
if (!result.IsSuccess)
    throw new InvalidOperationException(result.Error);
foreach (var role in result.Data.Added)
    Console.WriteLine(role.Id + " " + role.Name);
foreach (var key in result.Data.Existing)
    Console.WriteLine("Already exists: " + key);
```

مسیر: `POST /api/ManageRolesApi/AddRoles`. در هر درخواست ۱ تا ۱۰۰ نقش؛ `SourcePrimaryKey` کلید پایدار محلی (حداکثر ۵۰۰ کاراکتر) و `Name` الزامی هستند. کلیدهای تکراری داخل یک درخواست پس از Trim و بدون حساسیت به بزرگی حروف رد می‌شوند. `Existing` شامل کلیدهای موجود است، نه رکوردهای تازه. ارسال مجدد یک کلید موجود آن را بازنویسی نمی‌کند. این متد نقش را به هیچ کاربری اختصاص نمی‌دهد، Claim تعریف نمی‌کند و پرچم‌های نقش عمومی را نمی‌پذیرد. برای بیش از ۱۰۰ نقش، دسته‌های جداگانه ارسال کنید.

### دریافت نقش‌ها

```csharp
var result = await idsService.GetSoftwareRolesAsync(page: 1, search: "Inventory");
if (!result.IsSuccess)
    throw new InvalidOperationException(result.Error);
foreach (var role in result.Data.Roles)
    Console.WriteLine(role.SourcePrimaryKey + " " + role.Name);
var totalPages = (int)Math.Ceiling(result.Data.TotalCount / 25.0);
```

مسیر: `GET /api/ManageRolesApi/GetSoftwareRoles?page=1&search=Inventory`. شماره صفحه از ۱ شروع می‌شود؛ اندازه صفحه در سرور ثابت و ۲۵ است. جستجو بر اساس نام یا کلید محلی است و `TotalCount` تعداد کل نتایج فیلترشده است. `Id` شناسه GUID بیرساین و `SourcePrimaryKey` کلید نرم‌افزار شماست. برای پیمایش کامل، شماره صفحه را تا `totalPages` افزایش دهید؛ در صورت تغییر همزمان کاتالوگ نتایج صفحات ممکن است جابه‌جا شوند.

### خطاها و سازگاری

همیشه `IsSuccess` را قبل از استفاده از `Data` بررسی کنید. خطاهای API (از جمله `DuplicateRoleKey`، ۴۰۰، ۴۰۳ و ۴۰۴) با `IsSuccess = false` و `Error` گزارش می‌شوند. خطای دریافت توکن یا ارتباط شبکه به شکل `HttpRequestException` و لغو درخواست به شکل `OperationCanceledException` قابل مدیریت است. هر دو متد `CancellationToken` اختیاری دارند. سرور قدیمی ممکن است ۴۰۴ بدهد؛ در این حالت **به SendRolesAsync به‌صورت خودکار fallback نکنید** زیرا همگام‌سازی ناقص می‌تواند نقش‌های موجود را حذف کند.

نمونه‌های MVC هر دو فریم‌ورک در `samples` و راهنمای کامل در [Management APIs](https://github.com/FarshidRH/BirSignExtension/wiki/Management-APIs) قرار دارند.

تست قرارداد HTTP: `dotnet run --project tests/RoleCatalogueProtocolTests/RoleCatalogueProtocolTests.csproj -f net11.0` (با HttpMessageHandler شبیه‌سازی‌شده، بدون تغییر داده‌های Production).