using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Models;

namespace Smart_Pharmacy_Management_System.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. إنشاء الصلاحيات (Roles)
            string[] roles = { "Admin", "Pharmacist", "Cashier" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. إنشاء حساب Admin افتراضي
            var adminEmail = "admin@pharmacy.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(adminUser, "Admin@123");
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. التصنيفات الطبية (10 تصنيفات)
            var categoriesList = await context.Categories.ToListAsync();
            if (!categoriesList.Any())
            {
                categoriesList = new List<Category>
                {
                    new() { Name = "مسكنات وخافض حرارة", Description = "تسكين الآلام وخفض الحرارة" },
                    new() { Name = "مضادات حيوية", Description = "علاج العدوى البكتيرية" },
                    new() { Name = "فيتامينات ومكملات غذائية", Description = "دعم المناعة والفيتامينات والمعادن" },
                    new() { Name = "الجهاز الهضمي والمعدة", Description = "الحموضة، القولون، والهضم" },
                    new() { Name = "الجهاز التنفسي والبرد", Description = "الكحة، الاحتقان، والحساسية" },
                    new() { Name = "القلب والضغط والأوعية", Description = "تنظيم الضغط والسيولة والقلب" },
                    new() { Name = "السكري والغدد", Description = "ضبط سكر الدم والغدة الدرقية" },
                    new() { Name = "العظام والمفاصل والعضلات", Description = "التهابات المفاصل والآلام العضلية" },
                    new() { Name = "الجلدية والعناية الموضعية", Description = "كريمات ومراهم ومضادات الفطريات" },
                    new() { Name = "العيون والأذن والأنف", Description = "قطرات وبخاخات موضعية" }
                };

                context.Categories.AddRange(categoriesList);
                await context.SaveChangesAsync();
            }

            // 4. الموردون (6 موردين)
            var suppliersList = await context.Suppliers.ToListAsync();
            if (!suppliersList.Any())
            {
                suppliersList = new List<Supplier>
                {
                    new() { Name = "دلتا فارما للأدوية", Phone = "01010000001", Email = "sales@deltapharma.eg", Address = "العاشر من رمضان - المنطقة الصناعية" },
                    new() { Name = "المصرية الدولية للمستحضرات", Phone = "01010000002", Email = "orders@eipyco.eg", Address = "مدينة نصر - القاهرة" },
                    new() { Name = "سينا فارما للتوزيع الطبي", Phone = "01010000003", Email = "supply@sinapharma.eg", Address = "العبور - القليوبية" },
                    new() { Name = "إيفا فارما للرعاية الصحية", Phone = "01010000004", Email = "b2b@evapharma.eg", Address = "الجيزة - المنطقة الصناعية" },
                    new() { Name = "مالتي كير للمكملات والفيتامينات", Phone = "01010000005", Email = "info@multicare.eg", Address = "الإسكندرية - سموحة" },
                    new() { Name = "الشرق الأوسط للمستلزمات الطبية", Phone = "01010000006", Email = "care@memsupplies.eg", Address = "الزقازيق - الشرقية" }
                };

                context.Suppliers.AddRange(suppliersList);
                await context.SaveChangesAsync();
            }

            // 5. قائمة 100 دواء مختلف ومتنوع (الاسم، المادة الفعالة، التصنيف، السعر الأساسي، يتطلب روشتة؟)
            var uniqueCatalog = new (string Name, string Ingredient, string CategoryName, decimal Price, bool Rx)[]
            {
                ("Panadol Extra Caplets", "Paracetamol + Caffeine", "مسكنات وخافض حرارة", 45.00m, false),
                ("Panadol Advance 500mg", "Paracetamol", "مسكنات وخافض حرارة", 38.00m, false),
                ("Brufen 600mg Tablets", "Ibuprofen", "مسكنات وخافض حرارة", 65.00m, false),
                ("Cataflam 50mg Dragees", "Diclofenac Potassium", "مسكنات وخافض حرارة", 72.00m, false),
                ("Voltaren 75mg Ampoules", "Diclofenac Sodium", "مسكنات وخافض حرارة", 94.00m, true),
                ("Ketolac 30mg Ampoules", "Ketorolac Tromethamine", "مسكنات وخافض حرارة", 88.00m, true),
                ("Celebrex 200mg Capsules", "Celecoxib", "مسكنات وخافض حرارة", 165.00m, true),
                ("Paramol Syrup 120ml", "Paracetamol", "مسكنات وخافض حرارة", 34.00m, false),
                ("Novalgin 500mg Tablets", "Metamizole Sodium", "مسكنات وخافض حرارة", 48.00m, true),
                ("Doliprane 1000mg Tablets", "Paracetamol", "مسكنات وخافض حرارة", 56.00m, false),

                ("Augmentin 1g Tablets", "Amoxicillin + Clavulanic Acid", "مضادات حيوية", 145.00m, true),
                ("Augmentin 457mg/5ml Syrup", "Amoxicillin + Clavulanic Acid", "مضادات حيوية", 92.00m, true),
                ("Zithromax 500mg Capsules", "Azithromycin", "مضادات حيوية", 160.00m, true),
                ("Zithromax 200mg/5ml Suspension", "Azithromycin", "مضادات حيوية", 112.00m, true),
                ("Ciprofar 500mg Tablets", "Ciprofloxacin", "مضادات حيوية", 95.00m, true),
                ("Tavanic 500mg Tablets", "Levofloxacin", "مضادات حيوية", 138.00m, true),
                ("Dalacin C 300mg Capsules", "Clindamycin", "مضادات حيوية", 124.00m, true),
                ("Flagyl 500mg Tablets", "Metronidazole", "مضادات حيوية", 44.00m, true),
                ("Suprax 400mg Capsules", "Cefixime", "مضادات حيوية", 152.00m, true),
                ("Unasyn 375mg Tablets", "Sultamicillin Tosylate", "مضادات حيوية", 118.00m, true),

                ("Vitamin C 1000mg Effervescent", "Ascorbic Acid", "فيتامينات ومكملات غذائية", 85.00m, false),
                ("Vitamin D3 5000 IU Softgels", "Cholecalciferol", "فيتامينات ومكملات غذائية", 120.00m, false),
                ("Omega-3 Plus Capsules", "Fish Oil (EPA + DHA)", "فيتامينات ومكملات غذائية", 210.00m, false),
                ("Neurobion Ampoules", "Vitamin B1 + B6 + B12", "فيتامينات ومكملات غذائية", 78.00m, false),
                ("Milga Advance Tablets", "Benfotiamine + B6 + B12", "فيتامينات ومكملات غذائية", 115.00m, false),
                ("Osteocare Tablets", "Calcium + Vitamin D3 + Magnesium + Zinc", "فيتامينات ومكملات غذائية", 135.00m, false),
                ("Feroglobin Capsules", "Iron + Folic Acid + B12 + Zinc", "فيتامينات ومكملات غذائية", 128.00m, false),
                ("Folic Acid 5mg Tablets", "Folic Acid", "فيتامينات ومكملات غذائية", 29.00m, false),
                ("Zinc Origin 22mg Capsules", "Zinc Sulfate", "فيتامينات ومكملات غذائية", 62.00m, false),
                ("CoQ10 100mg Softgels", "Coenzyme Q10", "فيتامينات ومكملات غذائية", 240.00m, false),

                ("Nexium 40mg Capsules", "Esomeprazole", "الجهاز الهضمي والمعدة", 175.00m, true),
                ("Controloc 40mg Tablets", "Pantoprazole", "الجهاز الهضمي والمعدة", 150.00m, true),
                ("Gaviscon Advance Suspension", "Sodium Alginate + Potassium Bicarbonate", "الجهاز الهضمي والمعدة", 130.00m, false),
                ("Antinal 200mg Capsules", "Nifuroxazide", "الجهاز الهضمي والمعدة", 42.00m, false),
                ("Spasmomen 40mg Tablets", "Otilonium Bromide", "الجهاز الهضمي والمعدة", 115.00m, true),
                ("Duspatalin 200mg SR", "Mebeverine Hydrochloride", "الجهاز الهضمي والمعدة", 142.00m, true),
                ("Motilium 10mg Tablets", "Domperidone", "الجهاز الهضمي والمعدة", 54.00m, false),
                ("Buscopan 10mg Tablets", "Hyoscine Butylbromide", "الجهاز الهضمي والمعدة", 49.00m, false),
                ("Smecta Powder Sachets", "Diosmectite", "الجهاز الهضمي والمعدة", 67.00m, false),
                ("Maalox Plus Syrup 200ml", "Aluminum + Magnesium Hydroxide + Simethicone", "الجهاز الهضمي والمعدة", 58.00m, false),

                ("Telfast 180mg Tablets", "Fexofenadine Hydrochloride", "الجهاز التنفسي والبرد", 140.00m, false),
                ("Claritin 10mg Tablets", "Loratadine", "الجهاز التنفسي والبرد", 90.00m, false),
                ("Claritin Syrup 5mg/5ml", "Loratadine", "الجهاز التنفسي والبرد", 52.00m, false),
                ("Zyrtec 10mg Tablets", "Cetirizine Dihydrochloride", "الجهاز التنفسي والبرد", 74.00m, false),
                ("Aerius 5mg Tablets", "Desloratadine", "الجهاز التنفسي والبرد", 108.00m, false),
                ("Singulair 10mg Chewable", "Montelukast Sodium", "الجهاز التنفسي والبرد", 182.00m, true),
                ("Ventolin Evohaler 100mcg", "Salbutamol Sulfate", "الجهاز التنفسي والبرد", 126.00m, true),
                ("Flixotide Inhaler 125mcg", "Fluticasone Propionate", "الجهاز التنفسي والبرد", 215.00m, true),
                ("Mucotec Syrup 125ml", "Carbocisteine", "الجهاز التنفسي والبرد", 52.00m, false),
                ("Sinupret Forte Dragees", "Gentian Root + Primula Flower", "الجهاز التنفسي والبرد", 155.00m, false),

                ("Concor 5mg Tablets", "Bisoprolol Fumarate", "القلب والضغط والأوعية", 98.00m, true),
                ("Concor Plus 5/12.5mg", "Bisoprolol + Hydrochlorothiazide", "القلب والضغط والأوعية", 116.00m, true),
                ("Coversyl 5mg Tablets", "Perindopril Arginine", "القلب والضغط والأوعية", 165.00m, true),
                ("Lipitor 20mg Tablets", "Atorvastatin", "القلب والضغط والأوعية", 190.00m, true),
                ("Crestor 10mg Tablets", "Rosuvastatin Calcium", "القلب والضغط والأوعية", 198.00m, true),
                ("Plavix 75mg Tablets", "Clopidogrel", "القلب والضغط والأوعية", 220.00m, true),
                ("Valsartan 80mg Tablets", "Valsartan", "القلب والضغط والأوعية", 122.00m, true),
                ("Co-Diovan 160/12.5mg", "Valsartan + Hydrochlorothiazide", "القلب والضغط والأوعية", 184.00m, true),
                ("Norvasc 10mg Tablets", "Amlodipine", "القلب والضغط والأوعية", 148.00m, true),
                ("Lasix 40mg Tablets", "Furosemide", "القلب والضغط والأوعية", 36.00m, true),

                ("Glucophage XR 1000mg", "Metformin Hydrochloride", "السكري والغدد", 88.00m, true),
                ("Amaryl 3mg Tablets", "Glimepiride", "السكري والغدد", 76.00m, true),
                ("Euthyrox 50mcg Tablets", "Levothyroxine Sodium", "السكري والغدد", 68.00m, true),
                ("Euthyrox 100mcg Tablets", "Levothyroxine Sodium", "السكري والغدد", 79.00m, true),
                ("Janumet 50/1000mg", "Sitagliptin + Metformin", "السكري والغدد", 265.00m, true),
                ("Diamicron MR 60mg", "Gliclazide", "السكري والغدد", 114.00m, true),
                ("Trajenta 5mg Tablets", "Linagliptin", "السكري والغدد", 250.00m, true),
                ("Jardiance 10mg Tablets", "Empagliflozin", "السكري والغدد", 295.00m, true),
                ("Forxiga 10mg Tablets", "Dapagliflozin", "السكري والغدد", 285.00m, true),
                ("Galvus Met 50/1000mg", "Vildagliptin + Metformin", "السكري والغدد", 230.00m, true),

                ("Arcoxia 90mg Tablets", "Etoricoxib", "العظام والمفاصل والعضلات", 185.00m, true),
                ("Muscadol Tablets", "Paracetamol + Orphenadrine Citrate", "العظام والمفاصل والعضلات", 58.00m, false),
                ("Myolgin Capsules", "Paracetamol + Chlorzoxazone", "العظام والمفاصل والعضلات", 54.00m, false),
                ("Voltaren Emulgel 50g", "Diclofenac Diethylamine", "العظام والمفاصل والعضلات", 105.00m, false),
                ("Movex 15mg Tablets", "Meloxicam", "العظام والمفاصل والعضلات", 89.00m, true),
                ("Alphintern Tablets", "Chymotrypsin + Trypsin", "العظام والمفاصل والعضلات", 84.00m, false),
                ("Relaxon Capsules", "Chlorzoxazone + Paracetamol", "العظام والمفاصل والعضلات", 47.00m, false),
                ("Mobic 15mg Tablets", "Meloxicam", "العظام والمفاصل والعضلات", 132.00m, true),
                ("Deep Freeze Cold Gel", "Levomenthol", "العظام والمفاصل والعضلات", 96.00m, false),
                ("Jointace Collagen Tablets", "Glucosamine + Chondroitin + Collagen", "العظام والمفاصل والعضلات", 235.00m, false),

                ("Fucidin Cream 20g", "Fusidic Acid", "الجلدية والعناية الموضعية", 82.00m, false),
                ("Fucicort Cream 20g", "Fusidic Acid + Betamethasone", "الجلدية والعناية الموضعية", 98.00m, true),
                ("Canesten Cream 20g", "Clotrimazole", "الجلدية والعناية الموضعية", 64.00m, false),
                ("Dermovate Cream 25g", "Clobetasol Propionate", "الجلدية والعناية الموضعية", 70.00m, true),
                ("Bepanthen Ointment 30g", "Dexpanthenol", "الجلدية والعناية الموضعية", 125.00m, false),
                ("Panthenol Cream 50g", "Dexpanthenol", "الجلدية والعناية الموضعية", 46.00m, false),
                ("Betaderm Cream 30g", "Betamethasone Valerate", "الجلدية والعناية الموضعية", 43.00m, true),
                ("Ketoral Shampoo 120ml", "Ketoconazole", "الجلدية والعناية الموضعية", 75.00m, false),
                ("Vitacid 0.05% Cream", "Tretinoin", "الجلدية والعناية الموضعية", 51.00m, true),
                ("Acnemycin Topical Solution", "Erythromycin", "الجلدية والعناية الموضعية", 69.00m, true),

                ("Refresh Tears Eye Drops 15ml", "Carboxymethylcellulose Sodium", "العيون والأذن والأنف", 110.00m, false),
                ("Systane Ultra Eye Drops", "Polyethylene Glycol + Propylene Glycol", "العيون والأذن والأنف", 158.00m, false),
                ("Tobrex Eye Drops 5ml", "Tobramycin", "العيون والأذن والأنف", 66.00m, true),
                ("Vigamox Eye Drops 5ml", "Moxifloxacin Hydrochloride", "العيون والأذن والأنف", 134.00m, true),
                ("Xalatan Eye Drops 2.5ml", "Latanoprost", "العيون والأذن والأنف", 192.00m, true),
                ("Otrivin 0.1% Nasal Spray", "Xylometazoline Hydrochloride", "العيون والأذن والأنف", 60.00m, false),
                ("Nasacort AQ Nasal Spray", "Triamcinolone Acetonide", "العيون والأذن والأنف", 146.00m, true),
                ("Otocalm Ear Drops 10ml", "Phenazone + Benzocaine", "العيون والأذن والأنف", 41.00m, false),
                ("Floxabact Eye Drops 5ml", "Ofloxacin", "العيون والأذن والأنف", 72.00m, true),
                ("Hylo-Comod Eye Drops", "Sodium Hyaluronate", "العيون والأذن والأنف", 205.00m, false)
            };

            var existingMedicines = await context.Medicines.ToListAsync();
            var existingNames = new HashSet<string>(
                existingMedicines.Select(m => m.Name.Trim()),
                StringComparer.OrdinalIgnoreCase);

            var categoryByName = categoriesList
                .GroupBy(c => c.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var fallbackCategoryId = categoriesList.First().Id;
            var today = DateTime.Today;
            var toAdd = new List<Medicine>();

            for (int i = 0; i < uniqueCatalog.Length; i++)
            {
                var item = uniqueCatalog[i];
                if (existingNames.Contains(item.Name.Trim()))
                    continue;

                int catId = categoryByName.TryGetValue(item.CategoryName, out var foundId)
                    ? foundId
                    : fallbackCategoryId;

                int supId = suppliersList[i % suppliersList.Count].Id;

                // تنويع الصلاحية: منتهية، قريبة الانتهاء (خلال 30 يوم)، متوسطة، وطويلة
                DateTime expiry = (i % 12) switch
                {
                    0 => today.AddDays(-8),
                    1 => today.AddDays(9),
                    2 => today.AddDays(22),
                    3 => today.AddMonths(2),
                    4 => today.AddMonths(4),
                    5 => today.AddMonths(7),
                    _ => today.AddMonths(10 + (i % 18))
                };

                // تنويع الرصيد: بعض النواقص (<= 10) وبعض الأرصدة المتوسطة والعالية
                int stock = (i % 8) switch
                {
                    0 => 0,
                    1 => 5,
                    2 => 9,
                    3 => 18,
                    4 => 36,
                    5 => 64,
                    6 => 95,
                    _ => 140
                };

                var medicine = new Medicine
                {
                    Name = item.Name,
                    Barcode = $"622{200000 + i}",
                    ActiveIngredient = item.Ingredient,
                    Price = item.Price,
                    StockQuantity = stock,
                    ReorderLevel = 10,
                    ExpiryDate = expiry,
                    RequiresPrescription = item.Rx,
                    CategoryId = catId,
                    SupplierId = supId
                };

                if (stock > 0)
                {
                    int nearQty = stock > 4 ? stock / 3 : stock;
                    int farQty = stock - nearQty;

                    medicine.Batches.Add(new MedicineBatch
                    {
                        BatchNumber = $"B-{2000 + i}-A",
                        ExpiryDate = today.AddDays(10 + (i % 20)),
                        Quantity = nearQty,
                        UnitCost = Math.Round(item.Price * 0.72m, 2),
                        SupplierId = supId
                    });

                    if (farQty > 0)
                    {
                        medicine.Batches.Add(new MedicineBatch
                        {
                            BatchNumber = $"B-{2000 + i}-B",
                            ExpiryDate = expiry.AddMonths(6),
                            Quantity = farQty,
                            UnitCost = Math.Round(item.Price * 0.75m, 2),
                            SupplierId = supId
                        });
                    }
                }

                toAdd.Add(medicine);
            }

            if (toAdd.Any())
            {
                context.Medicines.AddRange(toAdd);
                await context.SaveChangesAsync();
            }

            // 6. التداخلات الدوائية (DrugInteractions)
            if (!await context.DrugInteractions.AnyAsync())
            {
                context.DrugInteractions.AddRange(
                    new DrugInteraction
                    {
                        ActiveIngredientA = "Ibuprofen",
                        ActiveIngredientB = "Diclofenac Potassium",
                        Severity = "Major",
                        Description = "الجمع بين مضادين للالتهاب غير الستيرويدي يزيد خطر قرح المعدة والنزيف."
                    },
                    new DrugInteraction
                    {
                        ActiveIngredientA = "Atorvastatin",
                        ActiveIngredientB = "Clopidogrel",
                        Severity = "Moderate",
                        Description = "قد يؤثر على فعالية بعض الأدوية؛ يُفضل مراجعة الطبيب أو الصيدلي."
                    },
                    new DrugInteraction
                    {
                        ActiveIngredientA = "Glimepiride",
                        ActiveIngredientB = "Ciprofloxacin",
                        Severity = "Moderate",
                        Description = "قد يسبب تقلبات في مستوى سكر الدم؛ راقب السكر بانتظام."
                    }
                );
                await context.SaveChangesAsync();
            }

            // 7. فاتورة شراء ومبيعات مبدئية مربوطة بالتشغيلات والأدوية
            if (!await context.PurchaseInvoices.AnyAsync() && !await context.Sales.AnyAsync())
            {
                var firstSupplierId = suppliersList.First().Id;
                var sampleMeds = await context.Medicines
                    .Include(m => m.Batches)
                    .Where(m => m.StockQuantity >= 5)
                    .Take(3)
                    .ToListAsync();

                if (sampleMeds.Count >= 2)
                {
                    var purchase = new PurchaseInvoice
                    {
                        InvoiceNumber = "PO-2026-001",
                        InvoiceDate = DateTime.Now.AddDays(-5),
                        SupplierId = firstSupplierId,
                        Notes = "فاتورة توريد مبدئية للتجربة والاختبار",
                        Items = sampleMeds.Select((m, idx) => new PurchaseInvoiceItem
                        {
                            MedicineId = m.Id,
                            BatchNumber = $"POB-{200 + idx}",
                            ExpiryDate = DateTime.Today.AddMonths(12),
                            Quantity = 10,
                            UnitCost = Math.Round(m.Price * 0.70m, 2)
                        }).ToList()
                    };
                    purchase.TotalAmount = purchase.Items.Sum(i => i.Quantity * i.UnitCost);
                    context.PurchaseInvoices.Add(purchase);

                    var sale = new Sale
                    {
                        SaleDate = DateTime.Now.AddDays(-1),
                        CustomerName = "عميل تجريبي",
                        HasPrescription = sampleMeds.Any(m => m.RequiresPrescription),
                        PrescriptionNotes = "فاتورة مبيعات مبدئية للمرتجعات والتقارير",
                        PharmacistId = adminUser?.Id,
                        SaleDetails = sampleMeds.Take(2).Select(m => new SaleDetail
                        {
                            MedicineId = m.Id,
                            MedicineBatchId = m.Batches.FirstOrDefault()?.Id,
                            Quantity = 2,
                            UnitPrice = m.Price
                        }).ToList()
                    };
                    sale.TotalAmount = sale.SaleDetails.Sum(d => d.Quantity * d.UnitPrice);
                    context.Sales.Add(sale);

                    await context.SaveChangesAsync();
                }
            }
        }
    }
}