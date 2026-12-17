namespace Smart_Pharmacy_Management_System.Services
{
    public class LanguageService
    {
        private static readonly Dictionary<string, Dictionary<string, string>> _translations = new()
        {
            ["en"] = new()
            {
                ["BrandName"] = "Smart_Pharmacy_Management_System",
                ["BrandSub"] = "Smart Pharmacy Suite",
                ["NavDashboard"] = "Dashboard",
                ["NavInventory"] = "Medicines & Stock",
                ["NavSafety"] = "Safety & Rx",
                ["NavPrivacy"] = "Privacy",
                ["HeroBadge"] = "Clinical Inventory & Safe Dispensing Platform",
                ["HeroTitle"] = "Precision Pharmacy Operations, Built for Patient Safety.",
                ["HeroDesc"] = "Monitor stock levels, active ingredients, batch expiration windows, prescription-required items, and daily dispensing invoices from one unified workspace.",
                ["TotalMedicines"] = "Cataloged Medicines",
                ["LowStock"] = "Low Stock Alerts",
                ["ExpiringSoon"] = "Expiry Watch (30d)",
                ["Invoices"] = "Dispensed Invoices",
                ["TableTitle"] = "Medicines & Stock Watchlist",
                ["Medicine"] = "Medicine",
                ["Ingredient"] = "Active Ingredient",
                ["Category"] = "Category",
                ["Stock"] = "Stock",
                ["Price"] = "Price",
                ["Expiry"] = "Expiry",
                ["Rx"] = "Rx / OTC",
                ["RxRequired"] = "Rx Required",
                ["Otc"] = "OTC",
                ["SearchPlaceholder"] = "Search medicine or active ingredient...",
                ["Apply"] = "Filter",
                ["Reset"] = "Reset"
            },
            ["ar"] = new()
            {
                ["BrandName"] = "فيتا كير",
                ["BrandSub"] = "نظام إدارة الصيدلية الذكي",
                ["NavDashboard"] = "الرئيسية",
                ["NavInventory"] = "الأدوية والمخزون",
                ["NavSafety"] = "السلامة والروشتات",
                ["NavPrivacy"] = "الخصوصية",
                ["HeroBadge"] = "منصة إدارة المخزون الطبي والصرف الآمن",
                ["HeroTitle"] = "إدارة صيدلية متكاملة بدقة طبية وسرعة عالية",
                ["HeroDesc"] = "متابعة رصيد المخزون والمواد الفعالة، تنبيهات الصلاحية والنواقص، التمييز بين الأدوية التي تحتاج روشتة طبية وأدوية الصرف المباشر، وإدارة الفواتير.",
                ["TotalMedicines"] = "إجمالي الأدوية المسجلة",
                ["LowStock"] = "تنبيهات النواقص (Stock)",
                ["ExpiringSoon"] = "قرب انتهاء الصلاحية",
                ["Invoices"] = "الفواتير المصروفة",
                ["TableTitle"] = "دليل الأدوية ومتابعة المخزون",
                ["Medicine"] = "اسم الدواء",
                ["Ingredient"] = "المادة الفعالة",
                ["Category"] = "التصنيف",
                ["Stock"] = "الرصيد",
                ["Price"] = "السعر",
                ["Expiry"] = "الصلاحية",
                ["Rx"] = "الروشتة",
                ["RxRequired"] = "يلزم روشتة (Rx)",
                ["Otc"] = "صرف مباشر (OTC)",
                ["SearchPlaceholder"] = "ابحث باسم الدواء أو المادة الفعالة...",
                ["Apply"] = "تطبيق",
                ["Reset"] = "إعادة ضبط"
            }
        };

        public string Get(string key, string lang)
        {
            var normalizedLang = lang == "ar" ? "ar" : "en";
            if (_translations.TryGetValue(normalizedLang, out var dict) && dict.TryGetValue(key, out var val))
            {
                return val;
            }
            return key;
        }
    }
}