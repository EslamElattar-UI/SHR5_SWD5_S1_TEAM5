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
