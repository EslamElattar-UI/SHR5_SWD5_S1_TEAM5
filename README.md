<p align="center">
  <img src="./Vitacare.svg" alt="VitaCare Banner" width="100%">
</p>

# 💊 نظام فيتا كير لإدارة الصيدليات الذكي (VitaCare — Smart Pharmacy Management System)

<div align="center">

  [![DEPI Track](https://img.shields.io/badge/DEPI-Full%20Stack%20.NET-0d9488?style=for-the-badge)](https://github.com/EslamElattar-UI)
  [![Framework](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2F%20Razor-0284c7?style=for-the-badge&logo=dotnet&logoColor=white)](https://github.com/EslamElattar-UI)
  [![Database](https://img.shields.io/badge/Database-SQL%20Server-1e293b?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://github.com/EslamElattar-UI)
  [![Dispensing Engine](https://img.shields.io/badge/Dispensing-FEFO%20Engine-059669?style=for-the-badge)](https://github.com/EslamElattar-UI)
  [![Localization & Theme](https://img.shields.io/badge/UI-RTL%20%7C%20LTR%20%26%20Dark%20Mode-7c3aed?style=for-the-badge)](https://github.com/EslamElattar-UI)

</div>

> [!IMPORTANT]
> **مشروع تخرج — مبادرة رواد مصر الرقمية (DEPI) | تراك Full Stack .NET (بالتعاون مع ITC)**  
> منصة ويب متكاملة لإدارة الصيدليات مبنية باستخدام **ASP.NET Core MVC** و **Entity Framework Core** و **SQL Server** و **ASP.NET Core Identity**، تركز على تطبيق معيار **FEFO (First-Expired, First-Out)** في صرف التشغيلات، ومتابعة المخزون والنواقص والصلاحية، وإدارة المشتريات والمبيعات والفواتير، مع دعم كامل للغتين العربية والإنجليزية (**RTL / LTR**) والوضعين النهاري والليلي (**Light / Dark Mode**) وتخصيص صفحات إدارة الحساب (`Account/Manage`).

---

## 🔐 بيانات الدخول الأولية للتجربة (Demo Credentials)
لتسهيل مراجعة وتقييم النظام من قبل لجنة التحكيم دون الحاجة لإنشاء حسابات جديدة في بيئة الاختبار، يرجى استبدال القيم التالية ببيانات حسابات الاختبار الفعلية في نسختك قبل التسليم النهائي:

| الدور (Role) | البريد الإلكتروني / اسم المستخدم | كلمة المرور (Password) | الوصف والصلاحيات (Description & Access) |
| :--- | :--- | :--- | :--- |
| 👨‍💼 **مدير / صيدلي (Admin / Pharmacist)** | `[demo-admin@vitacare.local]` | `[DemoPassword!123]` | إدارة كتالوج الأدوية والتشغيلات وفق **FEFO**، متابعة النواقص وتواريخ الصلاحية، إدارة المشتريات والمبيعات والفواتير، ومراجعة مؤشرات التشغيل. |
| 👤 **مستخدم مصادق عليه (Authenticated User)** | `[demo-user@vitacare.local]` | `[DemoUserPassword!123]` | الوصول إلى الواجهات المسموحة وإدارة بيانات الحساب الشخصية والأمان (`Profile`, `Email` مع التحقق بكلمة المرور الحالية، `ChangePassword`, `2FA`, و`PersonalData`). |

---

## 📌 الفهرس (Table of Contents)
1. [اسم المشروع وهويته (Project Brand & Identity)](#brand-identity)
2. [فكرة المشروع والمشكلة والحل (Core Concept, Problem & Solution)](#problem-solution)
3. [أهداف المشروع (Project Objectives)](#objectives)
4. [البنية المعمارية للنظام (System Architecture)](#architecture)
5. [نموذج قاعدة البيانات (Database Design & ERD)](#database-erd)
6. [سير العمل ومنطق الصرف FEFO (Core Workflows & FEFO Logic)](#fefo-workflows)
7. [أهم مميزات النظام (Key Features)](#key-features)
8. [إدارة الحسابات وتخصيص Identity (Identity & Account Management)](#identity-security)
9. [التقنيات والأدوات المستخدمة (Technology Stack)](#tech-stack)
10. [خطوات تشغيل المشروع (Getting Started & Setup)](#getting-started)
11. [لقطات وصور من المشروع (Screenshots & UI Showcase)](#screenshots)
12. [التحديات التي واجهتنا وكيفية حلها (Challenges & Solutions)](#challenges-solutions)
13. [الأفكار والتطويرات المستقبلية (Future Enhancements)](#future-enhancements)
14. [فريق العمل وروابط التسليم (Team Members & Deliverables Links)](#team-deliverables)

---

<a id="brand-identity"></a>
## 🌟 اسم المشروع وهويته (Project Brand & Identity)
* **اسم المشروع:** **VitaCare** (`فيتا كير — نظام إدارة الصيدليات الذكي`)
* **هوية المشروع:** نظام ويب صيدلاني يجمع بين الدقة التشغيلية في تتبع الأدوية والتشغيلات وسهولة الاستخدام اليومي.
* **الرمزية والهوية البصرية:**
  * يعتمد النظام على **Teal (`#0d9488`)** كلون أساسي و **Sky / Cyan (`#0284c7`)** كلون ثانوي يعكسان الطابع الطبي والوضوح البصري.
  * تُعرض العناصر والمحتوى داخل بطاقات `pharma-card` متسقة الحواف والتباين.
  * يدعم النظام التبديل بين اللغة العربية (**RTL**) واللغة الإنجليزية (**LTR**) عبر كوكي اللغة (`PharmaLang`) والثقافة الحالية، كما يدعم الوضع النهاري (**Light Mode**) والوضع الليلي (**Dark Mode**) عبر `data-pharma-theme`.

> [!TIP]
> 💡 **فلسفة التصميم وتجربة المستخدم في VitaCare:**
> * **وضوح البيانات التشغيلية:** تنظيم شاشات الأدوية والتشغيلات والمبيعات والمشتريات والفواتير بأسلوب يسهل قراءة الكميات وتواريخ الصلاحية بسرعة أثناء العمل اليومي.
> * **ثبات التجربة عبر جميع الصفحات:** الحفاظ على نفس هوية **VitaCare** واتجاه الصفحة (`RTL / LTR`) والوضع البصري (`Light / Dark Mode`) حتى داخل صفحات `Identity/Account/Manage` التي تميل في المشاريع الافتراضية للخروج عن تصميم التطبيق الرئيسي.

---

<a id="problem-solution"></a>
## 💡 فكرة المشروع والمشكلة والحل (Core Concept, Problem & Solution)

### المشكلة (Business Problem)
تواجه إدارة الصيدليات والمخزون الدوائي عدة تحديات عملية واضحة عند الاعتماد على المتابعة اليدوية أو الأنظمة غير المترابطة:
1. **تأخر رصد النواقص (Untracked Stock Shortages):** صعوبة متابعة انخفاض المخزون لحظياً قبل نفاد الأصناف المطلوبة بشكل مفاجئ.
2. **مخاطر الصلاحية والهدر (Expiry & Waste Risks):** وجود تشغيلات (`Batches`) قريبة من انتهاء الصلاحية أو منتهية الصلاحية بالفعل مما يرفع احتمالية الهدر المالي أو مخاطر الاستخدام غير الآمن.
3. **أخطاء تتبع التشغيلات وصرفها (Batch Tracking & Dispensing Errors):** غياب آلية واضحة ومنضبطة لصرف التشغيلات حسب الصلاحية ومع التحقق من الكميات المتاحة فعلياً.
4. **عدم اتساق واجهات الحساب واللغات/الأوضاع:** اختلاف شكل بعض الصفحات الإدارية أو صفحات الحساب عن هوية النظام أو فقدان إعدادات اللغة (`RTL / LTR`) والوضع الليلي والنهاري.

### الحل المقترح (Proposed Solution)
يوفر **VitaCare** منصة ويب مركزية متكاملة لإدارة عمليات الصيدلية وتنظيم المخزون والتشغيلات من خلال:
1. **تطبيق معيار FEFO (First-Expired, First-Out):** صرف التشغيلات ذات أقرب تاريخ انتهاء صلاحية أولاً لضمان استخدام المخزون الأقدم صلاحية قبل انتهائه.
2. **التحقق من الكمية الفعالة (`StockQuantity > 0`):** قصر الصرف والتشغيل الفعال على التشغيلات ذات الكمية المتاحة الموجبة واستبعاد التشغيلات الفارغة أو منتهية الصلاحية.
3. **إدارة متكاملة للمخزون والعمليات اليومية:** الربط بين كتالوج الأدوية، التشغيلات، المشتريات، المبيعات، الفواتير، ومتابعة النواقص والصلاحية.
4. **توحيد الهوية والأمان (`Identity/Account/Manage`):** تقديم واجهة موحدة بهوية **VitaCare** مع دعم **RTL / LTR** و **Light / Dark Mode** وضوابط أمان واضحة لإدارة الحسابات.

---

<a id="objectives"></a>
## 🎯 أهداف المشروع (Project Objectives)

تم تحديد أهداف مشروع **VitaCare** لتغطية الجوانب التشغيلية والهندسية والأمنية للنظام:

### 1. الأهداف التشغيلية وإدارة المخزون (Inventory & Operational Goals)
* **تطبيق قاعدة FEFO بدقة:** ضمان صرف التشغيلات المرتبة حسب أقرب تاريخ انتهاء صلاحية لتقليل الهدر الدوائي وتحسين دوران المخزون.
* **التحكم في الكميات والصلاحية:** التحقق من توفر الكمية (`StockQuantity > 0`) واستبعاد التشغيلات الفارغة أو منتهية الصلاحية أثناء الصرف.
* **تنظيم دورة المبيعات والمشتريات والفواتير:** ربط عمليات الشراء والتوريد بالبيع وإصدار الفواتير وتحديث أرصدة المخزون ومتابعة النواقص.

### 2. الأهداف التقنية والمعمارية (Technical & Architectural Goals)
* **بناء معمارية .NET منظمة:** فصل طبقة العرض (`Views` / `Razor Pages`) عن منطق الأعمال (`Controllers` و `PharmacyInventoryService`) وطبقة الهوية (`ASP.NET Core Identity`) وطبقة الوصول للبيانات (`Entity Framework Core` و `SQL Server`).
* **توحيد تخصيص صفحات Identity:** تخصيص صفحات `Areas/Identity/Pages/Account/Manage` يدوياً لتعمل بنفس تصميم **VitaCare** بدلاً من الاعتماد على القالب الافتراضي.

### 3. الأهداف الأمنية وتجربة المستخدم (Security & UX Goals)
* **تأمين عمليات إدارة الحساب:** اشتراط إدخال **كلمة المرور الحالية** والتحقق منها قبل السماح بتحديث البريد الإلكتروني، ودعم إدارة الملف الشخصي، تغيير كلمة المرور، المصادقة الثنائية (`2FA`)، والبيانات الشخصية.
* **دعم كامل لـ RTL / LTR و Dark / Light Mode:** توفير تجربة استخدام مرنة تدعم العربية والإنجليزية والوضعين النهاري والليلي عبر صفحات النظام.

---

<a id="architecture"></a>
## 🏗️ البنية المعمارية للنظام (System Architecture)

يعتمد **VitaCare** على بنية طبقية واضحة في **ASP.NET Core MVC** و **Razor Pages** مع **Entity Framework Core** و **SQL Server**، بحيث تكون كل طبقة مسؤولة عن دور محدد:

```text
+-------------------------------------------------------------------------+
|                        Presentation Layer (UI)                          |
|  ASP.NET Core MVC Views & Razor Pages                                   |
|  - Views/Shared/_Layout.cshtml (VitaCare Design, RTL/LTR, Dark/Light)   |
|  - Areas/Identity/Pages/Account/Manage/ (Manual Overrides: Index,       |
|    Email, ChangePassword, TwoFactorAuthentication, PersonalData)        |
+------------------------------------+------------------------------------+
                                     |
                                     v
+-------------------------------------------------------------------------+
|                  Application & Business Logic Layer                     |
|  - Controllers (إدارة طلبات الأدوية، التشغيلات، المشتريات، المبيعات)   |
|  - PharmacyInventoryService (تطبيق منطق صرف FEFO وقواعد المخزون)       |
+------------------+----------------------------------+-------------------+
                   |                                  |
                   v                                  v
+----------------------------------+ +------------------------------------+
|     Security & Identity Layer    | |    Data Access & Persistence       |
|     ASP.NET Core Identity        | |    Entity Framework Core &         |
|  - UserManager & SignInManager   | |    SQL Server                      |
|  - Password Check, 2FA & Account | |  - Relational Entities &           |
|    Management Operations         | |    Database Migrations             |
+----------------------------------+ +------------------------------------+

```
### شرح طبقات النظام
طبقة العرض (Presentation Layer): تضم واجهات ASP.NET Core MVC Views و Razor Pages المعتمدة على التصميم الموحد لـ VitaCare (#0d9488 و #0284c7 وبطاقات pharma-card)، وتدعم تبديل الاتجاه (RTL / LTR) والوضع البصري (Light / Dark Mode)، بالإضافة إلى التخصيصات اليدوية لصفحات Account/Manage.

طبقة التطبيق ومنطق الأعمال (Application & Business Logic Layer): تضم الـ Controllers وخدمة PharmacyInventoryService المسؤولة عن تنفيذ قواعد المخزون والتشغيلات ومنطق الصرف وفق FEFO.

طبقة الأمان والهوية (Security & Identity Layer): تعتمد على ASP.NET Core Identity (UserManager, SignInManager) لإدارة الحسابات، والتحقق من كلمات المرور، وإعدادات المصادقة الثنائية (2FA)، والعمليات المرتبطة بالبيانات الشخصية.

طبقة الوصول للبيانات (Data Access & Persistence Layer): تستخدم Entity Framework Core للتعامل مع قاعدة البيانات العلائقية SQL Server وتطبيق الـ Migrations وإدارة العلاقات بين الكيانات.


🗄️ نموذج قاعدة البيانات (<a id="database-erd"></a>
## 🗄️ نموذج قاعدة البيانات (Database Design & ERD)

تعتمد قاعدة البيانات العلائقية على **SQL Server** عبر **Entity Framework Core** وتنظم البيانات الأساسية للنظام حول الكيانات التالية:

### وصف الكيانات الأساسية

| الكيان (Entity) | الدور والوظيفة في النظام |
| :--- | :--- |
| **كيان المستخدمين والهوية (`Identity / Users`)** | يخزن بيانات المصادقة، البريد الإلكتروني، اسم المستخدم، رقم الهاتف، حالة المصادقة الثنائية (`TwoFactorEnabled`)، وإعدادات الأمان الخاصة بالحساب. |
| **كيان الأدوية (`Medicines`)** | يمثل كتالوج الأدوية الأساسي في الصيدلية وبيانات كل صنف وحالة توفره. |
| **كيان التشغيلات (`Batches`)** | يمثل التشغيلات المختلفة لكل دواء مع تتبع تاريخ انتهاء الصلاحية (`ExpiryDate`) والكمية المتاحة (`StockQuantity`) وفق قواعد الصرف (`StockQuantity > 0` و **FEFO**). |
| **كيانات المشتريات والمبيعات والفواتير (`Purchases & Sales / Invoices`)** | توثق عمليات توريد وشراء الأصناف، وعمليات البيع وإصدار الفواتير، وتحديث أرصدة التشغيلات والمخزون. |

---

<a id="fefo-workflows"></a>
## 🔄 سير العمل ومنطق الصرف FEFO (Core Workflows & FEFO Logic)

يعتمد تشغيل النظام على خطوات واضحة ومترابطة لضمان سلامة المخزون ودقة الفواتير:

### 1. إدارة كتالوج الأدوية والتشغيلات

* يتم تعريف الأدوية في النظام وإضافة التشغيلات (`Batches`) الخاصة بكل دواء مع تحديد تاريخ انتهاء الصلاحية والكمية المتاحة (`StockQuantity`).
* يتم الاعتماد على التشغيلات ذات الكمية الصالحة (`StockQuantity > 0`) مع استبعاد التشغيلات الفارغة أو منتهية الصلاحية من الصرف.

### 2. آلية الصرف وفق FEFO (First-Expired, First-Out)

عند صرف دواء أو تنفيذ عملية بيع تتطلب خصماً من المخزون:

* يتم النظر إلى التشغيلات المتاحة ذات الكمية الفعالة (`StockQuantity > 0`) وغير المنتهية الصلاحية.
* يتم ترتيب التشغيلات تصاعدياً حسب **أقرب تاريخ انتهاء صلاحية** (`First-Expired, First-Out`) بحيث تُصرف التشغيلة الأقرب للانتهاء أولاً.
* إذا كانت الكمية المطلوبة أكبر من رصيد التشغيلة الأولى، يتم استهلاك رصيدها ثم الانتقال إلى التشغيلة التالية الأقرب في تاريخ الانتهاء حتى اكتمال الكمية المطلوبة وتحديث الأرصدة.

### 3. إدارة المشتريات والمبيعات والفواتير والنواقص

* عند تسجيل عملية شراء/توريد، تُضاف الكميات وتُحدّث سجلات التشغيلات والمخزون.
* عند إتمام عملية بيع وإصدار فاتورة، يتم خصم الكميات وفق قواعد المخزون والصرف وتحديث حالة المخزون والنواقص وتواريخ الصلاحية.

### 4. إدارة الحساب والإعدادات

* يمكن للمستخدم إدارة ملفه الشخصي، وتحديث بريده الإلكتروني بعد تأكيد كلمة المرور الحالية، وتغيير كلمة المرور، وإدارة المصادقة الثنائية (`2FA`)، والتحكم في بياناته الشخصية من مكان موحد.

---

<a id="key-features"></a>
## 💎 أهم مميزات النظام (Key Features)

### المزايا التشغيلية والمخزنية

* **صرف التشغيلات بنظام FEFO:** أولوية واضحة للتشغيلات ذات أقرب تاريخ انتهاء صلاحية للحد من الهدر وتعزيز السلامة الدوائية.
* **التحقق من `StockQuantity > 0` واستبعاد غير الصالح:** منع الاعتماد على التشغيلات الفارغة أو منتهية الصلاحية أثناء الصرف.
* **إدارة الأدوية والتشغيلات والمشتريات والمبيعات والفواتير:** تغطية شاملة للعمليات الصيدلانية الأساسية ومتابعة النواقص والصلاحية.

### مزايا الحساب والواجهة والتجربة

* **تخصيص كامل لصفحات `Identity/Account/Manage`:** مطابقة صفحات إدارة الحساب لهوية **VitaCare** وتخطيط `_Layout.cshtml`.
* **دعم ثنائي اللغة والاتجاه (`RTL / LTR`):** تبديل سلس بين العربية والإنجليزية عبر كوكي اللغة (`PharmaLang`) والثقافة الحالية.
* **دعم الوضع النهاري والليلي (`Dark / Light Mode`):** تناسق بصري عبر `data-pharma-theme` وبطاقات `pharma-card` وألوان `Teal (#0d9488)` و `Sky (#0284c7)`.

---

<a id="identity-security"></a>
## 🔐 إدارة الحسابات وتخصيص Identity (Identity & Account Management)

تم إجراء تخصيصات يدوية (`Manual Overrides`) لصفحات **ASP.NET Core Identity** في المسار `Areas/Identity/Pages/Account/Manage` حتى تعمل جميعها ضمن هوية **VitaCare** وتخطيط `~/Views/Shared/_Layout.cshtml` مع تفعيل **Tag Helpers** في `_ViewImports.cshtml` ودعم **RTL / LTR** و **Dark / Light Mode**:

| الصفحة / المسار | الوظيفة الأساسية | التفاصيل البرمجية والأمنية |
| :--- | :--- | :--- |
| **الملف الشخصي (`Index.cshtml`)** | عرض بيانات الحساب وتحديث رقم الهاتف | يستخدم `UserManager.SetPhoneNumberAsync` لتحديث رقم الهاتف ويستدعي `SignInManager.RefreshSignInAsync` لتحديث جلسة المستخدم. |
| **البريد الإلكتروني (`Email.cshtml`)** | عرض البريد الحالي وتحديثه بأمان | يشترط إدخال **كلمة المرور الحالية** ويتحقق منها عبر `UserManager.CheckPasswordAsync` قبل السماح بتحديث البريد الإلكتروني واسم المستخدم. |
| **كلمة المرور (`ChangePassword.cshtml`)** | تغيير كلمة المرور الحالية | يتحقق من كلمة المرور الحالية والجديدة وتطابقها ثم ينفذ التغيير عبر `UserManager.ChangePasswordAsync`. |
| **المصادقة الثنائية (`TwoFactorAuthentication.cshtml`)** | إدارة المصادقة الثنائية (`2FA`) | يتيح تفعيل أو تعطيل `TwoFactorEnabled` ومتابعة حالة المصادقة الثنائية للحساب. |
| **البيانات الشخصية (`PersonalData.cshtml`)** | تنزيل البيانات أو حذف الحساب | يتيح تصدير/تحميل بيانات الحساب بصيغة `JSON` أو حذف الحساب نهائياً مع تسجيل الخروج. |

---

<a id="tech-stack"></a>
## 🛠️ التقنيات والأدوات المستخدمة (Technology Stack)

### البرمجة والهوية والبيانات

* **لغة البرمجة والإطار:** `C#`, `.NET`, `ASP.NET Core MVC`, `Razor Pages / Views`
* **إدارة الهوية والأمان:** `ASP.NET Core Identity`
* **قاعدة البيانات والـ ORM:** `Entity Framework Core`, `SQL Server`

### الواجهة والتطوير وإدارة الكود

* **الواجهة وتجربة المستخدم:** `HTML5`, `CSS3`, `JavaScript`, `Bootstrap`, `VitaCare Design System` (`#0d9488` Teal & `#0284c7` Sky، `pharma-card`، `RTL / LTR`، `Dark / Light Mode`)
* **بيئة التطوير وإدارة الكود:** `Visual Studio`, `Git & GitHub`

---

<a id="getting-started"></a>
## 🚀 خطوات تشغيل المشروع (Getting Started & Setup)

لتشغيل المشروع محلياً على جهازك، اتبع الخطوات التالية:

### المتطلبات الأساسية (Prerequisites)

* تثبيت **.NET SDK** المتوافق مع إصدار المشروع.
* تثبيت **SQL Server** (سواء النسخة الكاملة أو Express أو LocalDB).
* تثبيت **Visual Studio** أو محرر يدعم مشاريع ASP.NET Core.

### خطوات التجهيز والتشغيل

1. **استنساخ المستودع من GitHub:**
   ```bash
   git clone [YOUR_GITHUB_REPOSITORY_URL]
   cd [YOUR_PROJECT_FOLDER]PDF Booklet Link]
   ```
   


   <a id="screenshots"></a>
## 📸 لقطات وصور من المشروع (Screenshots & UI Showcase)

### الشاشات التشغيلية والمخزنية
* **لوحة التحكم الرئيسية (Dashboard):** تعرض ملخص العمليات والمخزون والتنبيهات بهوية VitaCare.
  ![Dashboard](Docs/Dashboard.jpeg)

* **الأدوية (Medicines):** تعرض كتالوج الأدوية والبيانات الأساسية لكل صنف.
  ![Medicines](Docs/Medicines.jpeg)

* **التشغيلات (Batches):** توضح إدارة التشغيلات وتواريخ الصلاحية والكميات.
  ![Batches](Docs/Batches.jpeg)

* **إدارة التشغيلات وصرف FEFO:** توضح تطبيق قاعدة `First-Expired, First-Out` وفلترة `StockQuantity > 0`.
  ![FEFO Dispensing](Docs/Fefo.jpeg)

* **تنبيهات النواقص (Low Stock):** تعرض الأصناف منخفضة الرصيد أو التي وصلت إلى 0 وحدة.
  ![Low Stocks](Docs/Low%20Stocks.jpeg)

* **نقطة البيع والمبيعات (POS):** تستعرض إتمام البيع وإصدار الفواتير وتحديث أرصدة المخزون.
  ![POS](Docs/Pos.jpeg)

### إدارة الحساب واللغات والأوضاع البصرية
* **إدارة الحساب والملف الشخصي (Profile / Account Manage):** تُظهر إعدادات الحساب بنفس تصميم النظام.
  ![Profile](Docs/Profile.jpeg)

* **لقطة إضافية للواجهة / الثيم:**
  ![UI Showcase](Docs/WhatsApp%20Image%202026-12-18%20at%201.40.23%20PM.jpeg)
---

<a id="challenges-solutions"></a>
## ⚠️ التحديات التي واجهتنا وكيفية حلها (Challenges & Solutions)

خلال تطوير مشروع **VitaCare**، واجهنا عدة تحديات تقنية وتنظيمية وتم التعامل معها بشكل عملي:

### 1. رجوع صفحات `Identity/Account/Manage` إلى القالب الافتراضي

* **التحدي:** عند فتح صفحات إدارة الحساب الافتراضية في Identity كانت تظهر بتصميم مختلف عن هوية **VitaCare** أو تفقد إعدادات اللغة والوضع البصري.
* **الحل:** قمنا بإنشاء `Overrides` يدوية لصفحات `Index` و`Email` و`ChangePassword` و`TwoFactorAuthentication` و`PersonalData` داخل `Areas/Identity/Pages/Account/Manage` وربطها بـ `~/Views/Shared/_Layout.cshtml` وتفعيل Tag Helpers في `_ViewImports.cshtml`.

### 2. تأمين تحديث البريد الإلكتروني

* **التحدي:** حماية عملية تغيير البريد الإلكتروني واسم المستخدم من أي تعديل غير موثق أثناء الجلسة.
* **الحل:** اشتراط إدخال كلمة المرور الحالية والتحقق منها عبر `UserManager.CheckPasswordAsync` قبل إتمام التحديث.

### 3. تنظيم صرف التشغيلات ومنع الأخطاء التشغيلية

* **التحدي:** ضمان عدم صرف تشغيلات منتهية الصلاحية أو نفدت كميتها أو إهمال الأولوية الزمنية للصلاحية.
* **الحل:** الاعتماد على ترتيب التشغيلات وفق **FEFO** مع التحقق من `StockQuantity > 0` واستبعاد التشغيلات الفارغة أو منتهية الصلاحية.

### 4. الحفاظ على تناسق `RTL / LTR` و `Dark / Light Mode`

* **التحدي:** ضمان اتساق الاتجاه والألوان والبطاقات (`pharma-card`) عند تغيير اللغة (`PharmaLang`) أو الوضع البصري (`data-pharma-theme`).
* **الحل:** توحيد متغيرات التصميم وقواعد الاتجاه والسمات في القالب الرئيسي والصفحات المخصصة.

---

<a id="future-enhancements"></a>
## 🔮 الأفكار والتطويرات المستقبلية (Future Enhancements)

في المراحل القادمة لتطوير **VitaCare**، نخطط للتوسع في المجالات التالية:

* 📱 **تطبيق هاتف محمول (`Mobile Application`):** تطوير تطبيق جوال مكمل لتسهيل المتابعة والعمليات السريعة من الهاتف.
* 🤖 **التنبؤ الذكي بالطلب (`AI Demand Forecasting`):** الاستفادة من بيانات المبيعات والاستهلاك لبناء نماذج تتنبأ بالطلب وتساعد في جدولة إعادة الطلب.
* 🏢 **التوسع متعدد الفروع (`Multi-Branch Scalability`):** دعم إدارة عدة فروع ومخزون مركزي وتقارير تحليلية أوسع.

---

<a id="team-deliverables"></a>
## 👥 فريق العمل وروابط التسليم (Team Members & Deliverables Links)

### بيانات الفريق والمشرف

* **المشروع:** VitaCare — Smart Pharmacy Management System
* **المبادرة / التراك:** DEPI — Full Stack .NET Track | ITC
* **المشرف:** `[Eng.Ibrahim Abd Al Hameed]`
* **أعضاء الفريق:**
  1. `[Eslam Mohammad Fathy]` — `[Leader & Analyst & Sales & Medicines]`
  2. `[Marwan Gomaa]` — `[Inventory and FEFO]`
  3. `[Abd Al-Rahman Ayman Hassan]` — `[Point Of Sales (POS)]`
  4. `[Hana Wael]` — `[Purchases]`
  5. `[Mariam Mohammad]` — `[UI & Reports & Dashboard]`
     
<div dir="rtl">

## روابط التسليم المطلوبة

- **مستودع الكود:** [GitHub Repository](https://github.com/EslamElattar-UI/SHR5_SWD5_S1_TEAM5/tree/main/VitaCare_Final)
- **الفيديو التعريفي (3 دقائق - MP4 1080p):** [فتح مجلد Drive](https://drive.google.com/drive/folders/1hU4-iED4dgkEs5_RzO1day-BiPPJoz8r?usp=sharing)
- **الإنفوجرافيك (16:9):** [فتح مجلد Drive](https://drive.google.com/drive/folders/1hU4-iED4dgkEs5_RzO1day-BiPPJoz8r?usp=sharing)
- **العرض التقديمي (PDF + Presentation):** [فتح مجلد Drive](https://drive.google.com/drive/folders/1hU4-iED4dgkEs5_RzO1day-BiPPJoz8r?usp=sharing)
- **كتيب المشروع (Project Booklet PDF):** [فتح مجلد Drive](https://drive.google.com/drive/folders/1hU4-iED4dgkEs5_RzO1day-BiPPJoz8r?usp=sharing)

</div>
