using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandTrade.Data;
using SecondHandTrade.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SecondHandTrade.Controllers
{
    public class DebugController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DebugController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddTestProduct()
        {
            try
            {
                // Admin kullanıcısını bul
                var adminUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "admin@secondhand.com");

                if (adminUser == null)
                {
                    return Content("Admin kullanıcısı bulunamadı! Önce giriş yapın.");
                }

                // Test ürünü oluştur
                var testProduct = new Product
                {
                    Title = "MANUEL TEST ÜRÜNÜ",
                    Description = "Bu debug controller ile eklenen bir test ürünüdür",
                    Price = 99.99m,
                    CategoryId = 1,
                    UserId = adminUser.Id,
                    CreatedDate = System.DateTime.Now,
                    IsActive = true
                };

                Console.WriteLine("Debug: Ürün oluşturuldu, veritabanına ekleniyor...");

                _context.Products.Add(testProduct);
                var result = await _context.SaveChangesAsync();

                Console.WriteLine($"Debug: SaveChangesAsync tamamlandı. Etkilenen kayıt: {result}");
                Console.WriteLine($"Debug: Yeni ürün ID: {testProduct.Id}");

                return Content($"BAŞARILI! Test ürünü eklendi. ID: {testProduct.Id}, Etkilenen kayıt: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug HATA: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                return Content($"HATA: {ex.Message} --- Inner: {ex.InnerException?.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckDatabase()
        {
            try
            {
                var userCount = await _context.Users.CountAsync();
                var categoryCount = await _context.Categories.CountAsync();
                var productCount = await _context.Products.CountAsync();

                var products = await _context.Products
                    .Include(p => p.User)
                    .Include(p => p.Category)
                    .ToListAsync();

                var result = $"<h3>Veritabanı Durumu</h3>";
                result += $"<p>Kullanıcı Sayısı: {userCount}</p>";
                result += $"<p>Kategori Sayısı: {categoryCount}</p>";
                result += $"<p>Ürün Sayısı: {productCount}</p>";

                if (products.Any())
                {
                    result += "<h4>Ürünler:</h4>";
                    foreach (var product in products)
                    {
                        result += $"<p>ID: {product.Id} - {product.Title} - Kullanıcı: {product.User?.Email} - Kategori: {product.Category?.Name}</p>";
                    }
                }
                else
                {
                    result += "<p style='color: red;'>VERİTABANINDA HİÇ ÜRÜN YOK!</p>";
                }

                return Content(result, "text/html");
            }
            catch (Exception ex)
            {
                return Content($"Veritabanı kontrol hatası: {ex.Message}");
            }
        }
    }
}