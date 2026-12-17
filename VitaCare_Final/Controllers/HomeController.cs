using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;
using Smart_Pharmacy_Management_System.Services;

namespace Smart_Pharmacy_Management_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly LanguageService _langService;
        private readonly PharmacyInventoryService _inventoryService;

        public HomeController(ApplicationDbContext context, LanguageService langService, PharmacyInventoryService inventoryService)
        {
            _context = context;
            _langService = langService;
            _inventoryService = inventoryService;
        }

        public async Task<IActionResult> Index(string? search, string? filter, int? limit = null)
        {
            var currentLang = Request.Cookies["PharmaLang"] == "ar" ? "ar" : "en";
            ViewBag.Lang = currentLang;
            ViewBag.Dir = currentLang == "ar" ? "rtl" : "ltr";
            ViewBag.LangService = _langService;

            if (User.Identity?.IsAuthenticated != true)
            {
                return View("AccessGateway");
            }

            var today = DateTime.Today;
            var expiryThreshold = today.AddDays(30);

            ViewBag.TotalMedicines = await _context.Medicines.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.TotalSuppliers = await _context.Suppliers.CountAsync();
            ViewBag.TotalSales = await _context.Sales.CountAsync();
            ViewBag.LowStockCount = await _context.Medicines.CountAsync(m => m.StockQuantity <= 10);
            ViewBag.ExpiringSoonCount = await _context.Medicines.CountAsync(m => m.ExpiryDate <= expiryThreshold);
            ViewBag.RxMedicinesCount = await _context.Medicines.CountAsync(m => m.RequiresPrescription);
            ViewBag.OtcMedicinesCount = await _context.Medicines.CountAsync(m => !m.RequiresPrescription);
            ViewBag.CurrentSearch = search ?? string.Empty;
            ViewBag.CurrentFilter = filter ?? "all";
            ViewBag.CurrentLimit = limit;

            var query = _context.Medicines
                .AsNoTracking()
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(m =>
                    m.Name.Contains(term) ||
                    m.ActiveIngredient.Contains(term) ||
                    (m.Category != null && m.Category.Name.Contains(term)));
            }

            query = filter switch
            {
                "low" => query.Where(m => m.StockQuantity <= 10),
                "expiring" => query.Where(m => m.ExpiryDate <= expiryThreshold),
                "rx" => query.Where(m => m.RequiresPrescription),
                "otc" => query.Where(m => !m.RequiresPrescription),
                _ => query
            };

            var orderedQuery = query
                .OrderBy(m => m.Name)
                .ThenBy(m => m.ExpiryDate);

            var medicines = limit.HasValue && limit.Value > 0
                ? await orderedQuery.Take(limit.Value).ToListAsync()
                : await orderedQuery.ToListAsync();

            ViewBag.DisplayedCount = medicines.Count;

            return View(medicines);
        }

        [HttpGet]
        public async Task<IActionResult> WatchlistRows(string? search, string? filter, int? limit = null)
        {
            var currentLang = Request.Cookies["PharmaLang"] == "ar" ? "ar" : "en";
            var today = DateTime.Today;
            var expiryThreshold = today.AddDays(30);

            var query = _context.Medicines
                .AsNoTracking()
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(m =>
                    m.Name.Contains(term) ||
                    m.ActiveIngredient.Contains(term) ||
                    (m.Category != null && m.Category.Name.Contains(term)));
            }

            query = filter switch
            {
                "low" => query.Where(m => m.StockQuantity <= 10),
                "expiring" => query.Where(m => m.ExpiryDate <= expiryThreshold),
                "rx" => query.Where(m => m.RequiresPrescription),
                "otc" => query.Where(m => !m.RequiresPrescription),
                _ => query
            };

            var orderedQuery = query
                .OrderBy(m => m.Name)
                .ThenBy(m => m.ExpiryDate);

            var medicines = limit.HasValue && limit.Value > 0
                ? await orderedQuery.Take(limit.Value).ToListAsync()
                : await orderedQuery.ToListAsync();

            var rows = medicines.Select(item =>
            {
                bool isLow = item.StockQuantity <= 10;
                bool isExpired = item.ExpiryDate.Date < today;
                bool isExpiring = !isExpired && item.ExpiryDate.Date <= expiryThreshold;

                return new
                {
                    id = item.Id,
                    name = item.Name,
                    activeIngredient = item.ActiveIngredient,
                    category = item.Category?.Name ?? "-",
                    stock = item.StockQuantity,
                    isLow = isLow,
                    priceFormatted = item.Price.ToString("0.00"),
                    expiryFormatted = item.ExpiryDate.ToString("yyyy-MM-dd"),
                    isExpired = isExpired,
                    isExpiring = isExpiring,
                    requiresPrescription = item.RequiresPrescription,
                    rxText = item.RequiresPrescription
                        ? _langService.Get("RxRequired", currentLang)
                        : _langService.Get("Otc", currentLang)
                };
            });

            return Json(rows);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string? returnUrl = null)
        {
            var selectedLang = culture == "ar" ? "ar" : "en";

            Response.Cookies.Append(
                "PharmaLang",
                selectedLang,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    HttpOnly = false,
                    SameSite = SameSiteMode.Lax
                });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}