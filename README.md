<div align="center">
  <img src="./Vitacare.svg" alt="VitaCare Banner" width="100%" />
</div>

<h1 align="center">💊 نظام فيتا كير لإدارة الصيدليات الذكي (VitaCare)</h1>

<p align="center">
  <img src="https://img.shields.io/badge/DEPI-Full%20Stack%20.NET-0d9488?style=for-the-badge&logo=dotnet&logoColor=white" alt="DEPI Track"/>
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2F%20Razor-0284c7?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core"/>
  <img src="https://img.shields.io/badge/DATABASE-SQL%20Server-1e293b?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server"/>
  <img src="https://img.shields.io/badge/INVENTORY-FEFO%20SYSTEM-059669?style=for-the-badge" alt="FEFO Logic"/>
  <img src="https://img.shields.io/badge/UI%2FUX-RTL%20%7C%20LTR%20%26%20Dark%20Mode-7c3aed?style=for-the-badge" alt="UI Support"/>
</p>

> [!IMPORTANT]
> **مشروع تخرج — مبادرة رواد مصر الرقمية (DEPI) | تراك Full Stack .NET (بالتعاون مع ITC)**  
> يعتمد النظام على آلية **FEFO (First-Expired, First-Out)** لتصريف التشغيلات الأقدم صلاحية أولاً، مع دعم كامل للعربية والإنجليزية (**RTL / LTR**) والوضع الليلي والنهاري، ووحدة إدارة حسابات مؤمّنة بـ **ASP.NET Core Identity**.

# 💊 VitaCare — Smart Pharmacy Management System

> **Graduation Project — Digital Egypt Pioneers Initiative (DEPI) | Full Stack .NET Track (in collaboration with ITC)**  
> A smart web-based pharmacy management system built with **ASP.NET Core MVC**, **Entity Framework Core**, **SQL Server**, and **ASP.NET Core Identity**, featuring **FEFO (First-Expired, First-Out)** batch dispensing, stock & expiry tracking, sales/purchases workflows, full **Arabic/English (RTL/LTR)** localization, and **Light/Dark** theme support.

---

## 🔐 بيانات الدخول الأولية للتجربة (Demo Credentials)

> **ملاحظة:** استبدل القيم التالية ببيانات حسابات الاختبار الفعلية في بيئة التطوير/العرض الخاصة بالمشروع قبل نشر الملف.

* **Admin / Pharmacist Account:**
  * **Email / Username:** `[demo-admin@vitacare.local]`
  * **Password:** `[DemoPassword!123]`
* **Standard Staff / User Account:**
  * **Email / Username:** `[demo-user@vitacare.local]`
  * **Password:** `[DemoUserPassword!123]`

---

## 📌 الفهرس (Table of Contents)

1. [اسم المشروع وهويته (Project Brand & Identity)](#اسم-المشروع-وهويته-project-brand--identity)
2. [فكرة المشروع والمشكلة والحل (Core Concept, Problem & Solution)](#فكرة-المشروع-والمشكلة-والحل-core-concept-problem--solution)
3. [أهداف المشروع (Project Objectives)](#أهداف-المشروع-project-objectives)
4. [البنية المعمارية للنظام (System Architecture)](#البنية-المعمارية-للنظام-system-architecture)
5. [نموذج قاعدة البيانات (Database Design & ERD)](#نموذج-قاعدة-البيانات-database-design--erd)
6. [سير العمل والعمليات الأساسية (Core Workflows & FEFO Logic)](#سير-العمل-والعمليات-الأساسية-core-workflows--fefo-logic)
7. [أهم مميزات النظام (Key Features)](#أهم-مميزات-النظام-key-features)
8. [إدارة الحسابات والأمان (Identity & Account Management)](#إدارة-الحسابات-والأمان-identity--account-management)
9. [التقنيات والأدوات المستخدمة (Technology Stack)](#التقنيات-والأدوات-المستخدمة-technology-stack)
10. [خطوات تشغيل المشروع (Getting Started & Setup)](#خطوات-تشغيل- المشروع-getting-started--setup)
11. [لقطات وصور من المشروع (Screenshots & UI Showcase)](#لقطات-وصور-من-المشروع-screenshots--ui-showcase)
12. [التحديات التي واجهتنا وكيفية حلها (Challenges & Solutions)](#التحديات-التي-واجهتنا-وكيفية-حلها-challenges--solutions)
13. [الأفكار والتطويرات المستقبلية (Future Enhancements)](#الأفكار-والتطويرات-المستقبلية-future-enhancements)
14. [فريق العمل وروابط التسليم (Team Members & Deliverables Links)](#فريق-العمل-وروابط-التسليم-team-members--deliverables-links)

---

## 🌟 اسم المشروع وهويته (Project Brand & Identity)

* **اسم النظام:** **VitaCare** (`فيتا كير — نظام إدارة الصيدليات الذكي`)
* **الهوية البصرية:** نظام تصميم موحد يعتمد على درجتي **Teal (`#0d9488`)** و **Sky / Cyan (`#0284c7`)** مع بطاقات `pharma-card` نظيفة ومتباينة.
* **الواجهة والاتجاه:** دعم كامل للغتين العربية (**RTL**) والإنجليزية (**LTR**) عبر كوكي اللغة (`PharmaLang`) والثقافة الحالية، مع دعم الوضع النهاري (**Light Mode**) والوضع الليلي (**Dark Mode**) عبر `data-pharma-theme`.

---

## 💡 فكرة المشروع والمشكلة والحل (Core Concept, Problem & Solution)

### المشكلة (Business Problem)
* صعوبة متابعة نواقص الأدوية لحظياً وتأخر التنبيه لإعادة الطلب.
* ارتفاع مخاطر الهدر المالي والسلامة الدوائية بسبب قرب انتهاء الصلاحية أو انتهاء صلاحية بعض التشغيلات (`Batches`).
* أخطاء المتابعة اليدوية للتشغيلات وعدم وجود آلية منظمة لصرف المخزون حسب الصلاحية.
* تشتت تجربة إدارة الحسابات الشخصية أو عدم تناسقها مع هوية النظام واللغات والأوضاع البصرية.

### الحل المقترح (Proposed Solution)
يوفر **VitaCare** منصة ويب مركزية متكاملة لإدارة عمليات الصيدلية اليومية من خلال:
* تتبع التشغيلات (`Batches`) وتواريخ الصلاحية وتطبيق منطق **FEFO (First-Expired, First-Out)** لصرف التشغيلات الأقدم صلاحية أولاً.
* عرض التشغيلات المتاحة ذات الكمية الفعالة (`StockQuantity > 0`) ومنع الاعتماد على التشغيلات الفارغة أو منتهية الصلاحية.
* ربط عمليات الشراء والمبيعات والفواتير والمخزون ضمن دورة عمل مترابطة.
* توحيد هوية **VitaCare** عبر واجهات النظام وصفحات إدارة الحساب (`Areas/Identity/Pages/Account/Manage`).

---

## 🎯 أهداف المشروع (Project Objectives)

1. **ضبط المخزون والصلاحية:** تقليل الفاقد الدوائي وتحسين دقة صرف التشغيلات عبر تطبيق قاعدة **FEFO**.
2. **أتمتة العمليات اليومية:** تنظيم إدارة الأدوية، التشغيلات، المشتريات، المبيعات، الفواتير، وتنبيهات النواقص.
3. **تعزيز أمان الحسابات:** توفير إدارة متكاملة للملف الشخصي، البريد الإلكتروني (مع التحقق من كلمة المرور الحالية)، كلمة المرور، المصادقة الثنائية (`2FA`)، والبيانات الشخصية.
4. **تقديم تجربة مستخدم متسقة:** دعم التبديل السلس بين العربية (`RTL`) والإنجليزية (`LTR`) وبين الوضع الليلي والنهاري عبر جميع الصفحات.

---

## 🏗️ البنية المعمارية للنظام (System Architecture)

يعتمد المشروع على معمارية ويب متعددة الطبقات باستخدام **ASP.NET Core MVC** و **Razor Pages** مع **Entity Framework Core**:

```text
+-------------------------------------------------------------------+
|                   Presentation Layer (UI)                       |
|  ASP.NET Core MVC Views & Razor Pages (_Layout.cshtml, pharma-card) |
|   Manual Identity/Manage Overrides (Index, Email, Password, 2FA,   |
|                     PersonalData) + RTL/LTR & Dark/Light          |
+---------------------------------+---------------------------------+
                                  |
                                  v
+-------------------------------------------------------------------+
|              Application & Business Logic Layer                   |
|        Controllers & PharmacyInventoryService (FEFO & Stock)      |
+-----------------+---------------------------------+---------------+
                  |                                 |
                  v                                 v
+---------------------------------+ +-------------------------------+
|     Security & Identity Layer   | | Data Access & Persistence     |
|     ASP.NET Core Identity       | | Entity Framework Core &       |
| (UserManager, SignInManager,    | | SQL Server                    |
|  Password & 2FA Management)     | |                               |
+---------------------------------+ +-------------------------------+

```

---

## 🗄️ نموذج قاعدة البيانات (Database Design & ERD)

تعتمد قاعدة البيانات العلائقية على **SQL Server** عبر **Entity Framework Core** وتضم الكيانات الرئيسية التالية:

* **Identity / Users:** إدارة المستخدمين، بيانات المصادقة، البريد الإلكتروني، رقم الهاتف، تفعيل المصادقة الثنائية (`TwoFactorEnabled`)، وإعدادات الأمان.
* **Medicines:** بيانات الأدوية الأساسية في الكتالوج وحالة توفرها.
* **Batches:** بيانات التشغيلات، تواريخ الانتهاء، والكميات المتاحة (`StockQuantity`) وفق قواعد الصرف (`StockQuantity > 0` و **FEFO**).
* **Purchases & Sales / Invoices:** تسجيل حركات التوريد والمشتريات، عمليات البيع وإصدار الفواتير، وتحديث أرصدة التشغيلات.

---

## 🔄 سير العمل والعمليات الأساسية (Core Workflows & FEFO Logic)

1. **إدارة الكتالوج والتشغيلات:** إضافة الأدوية وتسجيل تشغيلاتها وتواريخ صلاحيتها وكمياتها.
2. **صرف المخزون بنظام FEFO:** عند صرف الأدوية أو إتمام عمليات البيع، يتم إعطاء الأولوية للتشغيلة الأقرب لانتهاء الصلاحية (`First-Expired, First-Out`) مع التحقق من توفر كمية صالحة (`StockQuantity > 0`) واستبعاد التشغيلات المنتهية أو الفارغة.
3. **المشتريات والمبيعات والفواتير:** تحديث أرصدة المخزون والتشغيلات تلقائياً مع تسجيل الفواتير ومتابعة النواقص.
4. **إدارة الحساب:** تحديث بيانات المستخدم والتحكم في إعدادات الأمان من مكان موحد بنفس تصميم النظام.

---

## 💎 أهم مميزات النظام (Key Features)

* **نظام صرف FEFO:** ترتيب وتصريف التشغيلات حسب أقرب تاريخ انتهاء صلاحية لتقليل الهدر.
* **مراقبة المخزون والنواقص:** متابعة الأرصدة والكميات وتنبيهات النقص والصلاحية.
* **المبيعات والمشتريات والفواتير:** إدارة دورة البيع والشراء والفواتير بشكل منظم.
* **دعم ثنائي اللغة والاتجاه (`RTL / LTR`):** تبديل فوري بين العربية والإنجليزية مع ضبط اتجاه الصفحة.
* **الوضع الليلي والنهاري (`Dark / Light Mode`):** تناسق كامل للألوان والتباين في مختلف الصفحات.

---

## 🔐 إدارة الحسابات والأمان (Identity & Account Management)

تم تخصيص صفحات إدارة الحساب في المسار `Areas/Identity/Pages/Account/Manage` لتعمل بنفس هوية **VitaCare** وتخطيط `_Layout.cshtml` دون الرجوع إلى القالب الافتراضي:

* **الملف الشخصي (`Index.cshtml`):** عرض بيانات المستخدم وتحديث رقم الهاتف عبر `UserManager.SetPhoneNumberAsync` وتحديث الجلسة عبر `SignInManager.RefreshSignInAsync`.
* **البريد الإلكتروني (`Email.cshtml`):** عرض البريد الحالي وتحديثه مع اشتراط إدخال **كلمة المرور الحالية** والتحقق منها عبر `UserManager.CheckPasswordAsync` قبل تغيير البريد واسم المستخدم.
* **كلمة المرور (`ChangePassword.cshtml`):** تغيير كلمة المرور الحالية بأخرى جديدة عبر `UserManager.ChangePasswordAsync` بعد التحقق من التطابق.
* **المصادقة الثنائية (`TwoFactorAuthentication.cshtml`):** تفعيل أو تعطيل `TwoFactorEnabled` للمستخدم الحالي.
* **البيانات الشخصية (`PersonalData.cshtml`):** تحميل بيانات الحساب بصيغة `JSON` أو حذف الحساب نهائياً مع تسجيل الخروج.

---

## 🛠️ التقنيات والأدوات المستخدمة (Technology Stack)

* **Backend & Framework:** `C#`, `.NET`, `ASP.NET Core MVC`, `Razor Pages / Views`, `ASP.NET Core Identity`
* **Database & ORM:** `Entity Framework Core`, `SQL Server`
* **Frontend & UI/UX:** `HTML5`, `CSS3`, `JavaScript`, `Bootstrap`, `VitaCare Design System` (`#0d9488` Teal & `#0284c7` Sky)
* **Development & Collaboration:** `Visual Studio`, `Git & GitHub`

---

## 🚀 خطوات تشغيل المشروع (Getting Started & Setup)

### المتطلبات الأساسية (Prerequisites)

* `.NET SDK` متوافق مع إصدار المشروع
* `SQL Server` (أو SQL Server Express / LocalDB)
* `Visual Studio` أو محرر يدعم مشاريع ASP.NET Core

### خطوات التجهيز والتشغيل

1. **استنساخ المشروع من GitHub:**
```bash
git clone [YOUR_GITHUB_REPOSITORY_URL]
cd [YOUR_PROJECT_FOLDER]

```


2. **إعداد سلسلة الاتصال بقاعدة البيانات (`ConnectionStrings`):**
* راجع ملف `appsettings.json` أو `appsettings.Development.json` واضبط `DefaultConnection` لتشير إلى خادم `SQL Server` الخاص بك.


3. **تطبيق الـ Migrations وإنشاء قاعدة البيانات:**
```bash
dotnet ef database update

```


4. **تشغيل التطبيق:**
```bash
dotnet run

```


أو شغّل المشروع مباشرة من **Visual Studio** باستخدام `IIS Express` أو `Kestrel`.

---

## 📸 لقطات وصور من المشروع (Screenshots & UI Showcase)

> **تعليمات الإدراج:** ارفع صور الشاشات داخل مجلد في الريبو (مثل `docs/screenshots/`) ثم استبدل المسارات أدناه بالأسماء الفعلية للصور.

* **لوحة التحكم الرئيسية (`Dashboard`):** `![Dashboard](docs/screenshots/dashboard.png)`
* **الأدوية والتشغيلات وصرف FEFO (`Medicines & FEFO Batches`):** `![Medicines and Batches](docs/screenshots/batches-fefo.png)`
* **المبيعات والفواتير (`Sales & Invoices`):** `![Sales and Invoices](docs/screenshots/sales-invoices.png)`
* **إدارة الحساب والأمان (`Account Manage - Profile / Email / Password / 2FA / Personal Data`):** `![Account Management](docs/screenshots/account-manage.png)`
* **التبديل بين العربية/الإنجليزية والوضع الليلي/النهاري (`RTL/LTR & Dark/Light Mode`):** `![Themes and Localization](docs/screenshots/themes-rtl-ltr.png)`

---

## ⚠️ التحديات التي واجهتنا وكيفية حلها (Challenges & Solutions)

* **رجوع صفحات `Identity/Account/Manage` للتصميم الافتراضي:** تم حل المشكلة بإنشاء `Overrides` يدوية لصفحات `Index` و`Email` و`ChangePassword` و`TwoFactorAuthentication` و`PersonalData` داخل `Areas/Identity/Pages/Account/Manage` وربطها بـ `~/Views/Shared/_Layout.cshtml` وتفعيل Tag Helpers في `_ViewImports.cshtml`.
* **تأمين تحديث البريد الإلكتروني:** تم إضافة التحقق من كلمة المرور الحالية (`CheckPasswordAsync`) قبل السماح بتحديث البريد الإلكتروني واسم المستخدم.
* **تطبيق منطق التشغيلات والصلاحية بدقة:** تم تنظيم صرف التشغيلات وفق **FEFO** مع مراعاة الكميات المتاحة (`StockQuantity > 0`) واستبعاد التشغيلات منتهية الصلاحية أو الفارغة.

---

## 🧠 الأفكار والتطويرات المستقبلية (Future Enhancements)

* تطوير تطبيق هاتف محمول مكمل للنظام (`Mobile Application`).
* إضافة نماذج ذكاء اصطناعي للتنبؤ بالطلب ونسب الاستهلاك واقتراح أوامر الشراء الذكية (`AI Demand Forecasting`).
* توسيع التقارير التحليلية ودعم إدارة الفروع المتعددة (`Multi-Branch Scalability`).

---

## 👥 فريق العمل وروابط التسليم (Team Members & Deliverables Links)

### أعضاء الفريق والمشرف

* **المشروع:** VitaCare — Smart Pharmacy Management System
* **المبادرة / التراك:** DEPI — Full Stack .NET Track | ITC
* **المشرف الأكاديمي / المشرف:** `[Supervisor Name]`
* **أعضاء الفريق:**
1. `[Member 1 Name]` — `[Role]`
2. `[Member 2 Name]` — `[Role]`
3. `[Member 3 Name]` — `[Role]`
4. `[Member 4 Name]` — `[Role]`
5. `[Member 5 Name]` — `[Role]`



### روابط التسليم المطلوبة

* **مستودع الكود (`GitHub Repository`):** `[GitHub Repo URL]`
* **الفيديو التعريفي (3 دقائق - MP4 1080p):** `[Video Link - Google Drive / YouTube]`
* **الإنفوجرافيك (16:9):** `[Infographic Link - Google Drive]`
* **العرض التقديمي (`Presentation` + نسخة `PDF`):** `[Presentation Link]`
* **كتيب المشروع (`Project Booklet PDF`):** `[PDF Booklet Link]`

```[cite: 13, 22, 23, 24]

---

### لمسة أخيرة قبل المناقشة بكرة
لما تفتح ملف `README.md` على GitHub بعد الرفع، تأكد إن الروابط الداخلية في **الفهرس** شغالة تماماً (لو GitHub ولّد `anchor` مختلف لأي عنوان عربي أو إنجليزي، اضغط على العنوان نفسه في صفحة الـ README وانسخ رابطه المباشر عشان الفهرس ينقلك عليه بدقة).

تحب نجهّز بعد كده **محتوى فصول كتيب الـ PDF السبعة** أو **أهم الأسئلة اللي ممكن تسألها لجنة المناقشة على VitaCare**؟

```
