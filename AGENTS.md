# AutoSphere

اقرأ [القواعد العامة](TEAM.md) و[خطة التسليم](MILESTONES.md) قبل البدء.

واجهة Angular تتصل بـ ASP.NET Core. وحدات الورشة والمخزون والفوترة تتشارك SQL Server. النشر للبحث مؤجل عبر Outbox. أضف أدوار المخزن والمحاسب عند الوصول لمهامهما.

Angular → API → Workshop / Stock / Billing → SQL → Outbox → Search

## S03 • تسجيل مركبة وفتح أمر معزول بالفرع

- [AS01 • هوية المستخدم والفرع](BACKLOG.md#as01)
- [AS02 • تسجيل العميل والمركبة](BACKLOG.md#as02)
- [AS03 • فتح أمر شغل](BACKLOG.md#as03)

## S04 • تقدير قابل للمراجعة وقائمة ورشة

- [AS04 • قائمة الورشة](BACKLOG.md#as04)
- [AS05 • بنود التقدير](BACKLOG.md#as05)
- [AS06 • تقديم التقدير](BACKLOG.md#as06)

## S05 • اعتماد وحجز وتسوية تحت التزامن

- [AS07 • قرار الموافقة](BACKLOG.md#as07)
- [AS08 • حجز آخر قطعة](BACKLOG.md#as08)
- [AS09 • تنفيذ وإلغاء العمل](BACKLOG.md#as09)

## S06 • فاتورة ولوحة متابعة وأحداث بحث

- [AS10 • فاتورة قابلة للمراجعة](BACKLOG.md#as10)
- [AS11 • لوحة مؤشرات ثنائية اللغة](BACKLOG.md#as11)
- [AS12 • نشر أحداث البحث](BACKLOG.md#as12)

## S07 • بحث آمن وتسليم تجربة الورشة

- [AS13 • بحث أوامر الورشة](BACKLOG.md#as13)
- [AS14 • اختبار المسار الكامل](BACKLOG.md#as14)
- [AS15 • إصدار الورشة](BACKLOG.md#as15)


Read [engineering rules](TEAM.md) before edits. Use [TRACKER.md](TRACKER.md) and update the evidence column after verification. The offline sample is not a completed backlog item.

## Delivery rules for v0.2

SQL is authoritative. Use composite branch keys, a unique operation key and atomic conditional stock updates. Re-read availability inside the transaction. Never rely on the preview for actual reservation. Test two real SQL sessions competing for the last unit.

Read [product](PRODUCT.md), [milestones](MILESTONES.md) and the task before coding. Keep controllers thin. Use EF Core LINQ projections and cancellation for reads. Put domain invariants in C# and database constraints. Include reviewed migration SQL and an upgrade/restore test. Use OpenAPI, typed errors and scoped authorization. Require idempotency keys for side effects and If-Match on mutable versions. Cover Angular loading, empty, denied and retry states. Run dotnet run --project PolicyChecks.csproj and the API smoke check. Record what actually ran in TRACKER. Never mark a story complete from a sample.

- [AS16 • حجز الفني ومساحة الصيانة](BACKLOG.md#as16)
- [AS17 • تسجيل وقت العمل الفعلي](BACKLOG.md#as17)
- [AS18 • تحويل قطع بين الفروع](BACKLOG.md#as18)
- [AS19 • الضمان وتقسيم التكلفة](BACKLOG.md#as19)
- [AS20 • إشعارات دائنة جزئية](BACKLOG.md#as20)
- [AS21 • مطابقة دفتر الورشة](BACKLOG.md#as21)
