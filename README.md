# MarketHub API 🛒

منصة تجارة إلكترونية (Multi-Vendor Marketplace) مبنية بـ **ASP.NET Core Web API** معمارية **Clean Architecture**، تدعم بيع المنتجات بواسطة أكثر من تاجر (Vendor)، مع نظام سلة مشتريات، طلبات، ومصادقة كاملة عبر JWT.

---

## 🏗️ المعمارية (Clean Architecture)

الحل مقسّم إلى 4 مشاريع، كل طبقة مسؤولة عن حاجة واحدة فقط، والاعتماد (Dependency) دايماً بيتّجه للداخل:

```
MarketHub.slnx
│
├── MarketHub.Api            → طبقة العرض (Controllers, GraphQL, Middleware, Swagger)
├── MarketHub.Application    → طبقة منطق الأعمال (CQRS Commands/Queries, DTOs, Validation)
├── MarketHub.Domain         → الطبقة الأساسية (Entities, Enums, Domain Events)
└── MarketHub.Infrastructure → طبقة البيانات (EF Core, Repositories, JWT, Identity, Migrations)
```

| المشروع | المسؤولية | يعتمد على |
|---|---|---|
| **Domain** | الكيانات الأساسية (Product, Order, Cart...) و Domain Events | لا شيء |
| **Application** | حالات الاستخدام بنمط CQRS (Command/Query + Handler) وواجهات الـ Repositories | Domain |
| **Infrastructure** | تنفيذ الواجهات: قاعدة البيانات، المستودعات، توليد الـ JWT، الـ Identity | Application, Domain |
| **Api** | نقاط النهاية (REST + GraphQL)، المصادقة، ومعالجة الأخطاء | Application, Infrastructure |

---

## 🛠️ التقنيات المستخدمة

- **ASP.NET Core 10** — Web API
- **Entity Framework Core 10** + **SQL Server** — قاعدة البيانات
- **MediatR** — نمط CQRS (فصل الأوامر عن الاستعلامات)
- **FluentValidation** — التحقق من صحة المدخلات
- **HotChocolate (GraphQL)** — نقطة نهاية `/graphql` مع Filtering و Sorting و Projections
- **ASP.NET Core Identity** — إدارة المستخدمين والأدوار
- **JWT (Access + Refresh Tokens)** — المصادقة
- **Swagger / Swashbuckle** — توثيق واختبار الـ API
- **Optimistic Concurrency** — عبر عمود `RowVersion` في جدول المنتجات

---

## ✨ المزايا الرئيسية

### 1. المصادقة والأدوار (Authentication & Authorization)
- تسجيل مستخدم جديد وتسجيل الدخول وإصدار **JWT** مع **Refresh Token** له تاريخ انتهاء.
- ثلاثة أدوار يتم إنشاؤها تلقائياً عند تشغيل التطبيق (Seeding):
  - **Admin** — يُنشأ حساب أدمن افتراضي من ملف الإعدادات.
  - **Vendor** — التاجر الذي يضيف ويدير منتجاته.
  - **User** — العميل الذي يتسوق ويطلب.
- زر Authorization جاهز في Swagger لإدخال الـ Token مباشرة.

### 2. المنتجات (Products)
- إضافة / تعديل / حذف المنتجات بواسطة الـ Vendor.
- **Soft Delete** — الحذف لا يمسح السجل فعلياً بل يعلمه بـ `IsDeleted`.
- عرض كل المنتجات مع **Pagination**.
- كل منتج مرتبط بـ **Category** و **Vendor**.

### 3. التصنيفات (Categories)
- إدارة كاملة (إنشاء / تعديل / حذف / عرض) للتصنيفات.

### 4. السلة (Cart)
- لكل عميل **سلة نشطة واحدة** (`Active Cart`).
- إضافة منتجات بكميات، عرض السلة الحالية، وتفريغها.

### 5. الطلبات (Orders)
- **Checkout** — تحويل محتويات السلة النشطة إلى طلب بعنوان شحن.
- الطلب يبدأ بحالة `Pending` ويمكن تحديث حالته (انظر `OrderStatus`).
- العميل يعرض طلباته، والـ Vendor يعرض عناصر الطلبات الخاصة بمنتجاته.
- عند إنشاء طلب يتم إطلاق **Domain Event** باسم `OrderPlacedEvent` ويعالجه `OrderPlacedEventHandler` في طبقة الـ Infrastructure.

### 6. GraphQL
- نقطة نهاية `/graphql` مع واجهة **Banana Cake Pop** التفاعلية.
- تدعم **Filtering / Sorting / Projections** للاستعلامات المرنة بدل كتابة Endpoints كثيرة.

### 7. معالجة الأخطاء الموحدة
- `ExceptionMiddleware` يعترض أي استثناء غير معالج ويعيد رد JSON موحّد بدل ردود ASP.NET الافتراضية.

---

## 📡 أهم نقاط النهاية (REST Endpoints)

| الوحدة | Method | المسار | الوظيفة |
|---|---|---|---|
| Auth | POST | `/api/auth/register` | تسجيل مستخدم جديد |
| Auth | POST | `/api/auth/login` | تسجيل الدخول وإصدار Token |
| Products | GET | `/api/products/getall` | عرض المنتجات مع Pagination |
| Products | GET | `/api/products/getbyid/{id}` | تفاصيل منتج |
| Products | POST / PUT / DELETE | `/api/products` | إدارة المنتجات (Vendor) |
| Categories | GET | `/api/categories/getall` | عرض التصنيفات |
| Categories | POST / PUT / DELETE | `/api/categories/...` | إدارة التصنيفات |
| Cart | GET | `/api/cart/getactive` | السلة النشطة للعميل |
| Cart | POST | `/api/cart/ADDitems` | إضافة عنصر للسلة |
| Cart | DELETE | `/api/cart/clear` | تفريغ السلة |
| Orders | POST | `/api/orders/checkout` | إنشاء طلب من السلة |
| Orders | PUT | `/api/orders/{id}/status` | تحديث حالة الطلب |
| Orders | GET | `/api/orders/getcustomer` | طلبات العميل |
| Orders | GET | `/api/orders/getvendor` | طلبات الـ Vendor |

---

## 🗃️ قاعدة البيانات

الكيانات الرئيسية (كلها ترث من `BaseEntity` الذي يوفر `Id`, `CreatedAt`, `UpdatedAt`, `IsDeleted`):

- `ApplicationUser` / `ApplicationRole` — المستخدمون والأدوار (Identity).
- `Category` → تحتوي عدة `Product`.
- `Product` — الاسم، الوصف، السعر، الصورة، المخزون، الـ Vendor، وحقل `RowVersion` للحماية من التعديل المتزامن.
- `ShoppingCart` + `CartItem` — سلة العميل وعناصرها.
- `Order` + `OrderItem` — الطلب وعناصره مع `OrderStatus`.
- `RefreshToken` — التوكنات القابلة للتجديد.

الـ Migrations موجودة في `MarketHub.Infrastructure/Migrations`:
1. `InitialCreate` — إنشاء الجداول الأساسية.
2. `AddSprint3CartAndOrder` — إضافة السلة والطلبات.
3. `AddSoftDeleteColumn` — إضافة الحذف الناعم.

---

## 🚀 التشغيل محلياً

### المتطلبات
- .NET 10 SDK
- SQL Server (LocalDB أو كامل)

### الخطوات

```bash
# 1) استرجاع الحزم
dotnet restore

# 2) تعديل الـ Connection String في:
#    MarketHub.Api/appsettings.json  ← مفتاح ConnectionStrings:DefaultConnection

# 3) إنشاء قاعدة البيانات من الـ Migrations
dotnet ef database update --project MarketHub.Infrastructure --startup-project MarketHub.Api

# 4) تشغيل المشروع
dotnet run --project MarketHub.Api
```

### الواجهات بعد التشغيل
- **Swagger UI:** `https://localhost:<port>/swagger`
- **GraphQL IDE:** `https://localhost:<port>/graphql`

### إعدادات مهمة في `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=MarketHub;..."
  },
  "JwtSettings": {
    "Issuer": "...",
    "Audience": "...",
    "Secret": "<مفتاح طويل سرّي>"
  },
  "AdminSettings": {
    "Email": "admin@markethub.com",
    "Password": "Admin@12345"
  }
}
```

> ⚠️ **ملاحظة أمنية:** لا تضع `Secret` أو كلمات المرور الحقيقية في الملف عند الرفع لبيئة إنتاج — استخدم User Secrets أو متغيرات البيئة (Environment Variables).

---

## 📁 هيكل مجلد Application (نمط CQRS)

```
MarketHub.Application/
├── Authentication/   → Login / Register / Response
├── Products/         → Commands + Queries + DTOs
├── Categories/       → Commands + Queries + DTOs
├── Cart/             → Commands + Queries + DTOs
├── Orders/           → Commands + Queries + DTOs
├── Common/Behaviors/ → Pipeline Behaviors (مثل Validation Behavior)
├── Common/Models/    → نماذج مشتركة (مثل PagedResult)
└── Interface/        → واجهات الـ Repositories والخدمات (IUnitOfWork, IJwtProvider ...)
```

كل عملية تمر على المسار:
**Controller → Command/Query (MediatR) → Validation (FluentValidation) → Handler → Repository → Database**
