using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecondHandTrade.Models;
using SecondHandTrade.Repositories;
using System.Threading.Tasks;

namespace SecondHandTrade.Controllers
{
    // Admin rolü için yetkilendirme — güvenlik kontrolü
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            // Güvenlik amacıyla null referans koruması (uygulamayı etkilemez)
            _ = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));

            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            Console.WriteLine("=== KATEGORİ CREATE BAŞLADI ===");
            Console.WriteLine($"Kategori Adı: {category.Name}");
            Console.WriteLine($"Açıklama: {category.Description}");
            Console.WriteLine($"ModelState IsValid: {ModelState.IsValid}");

            // GEREKSİZ MODELSTATE HATALARINI TEMİZLEYELİM
            ModelState.Remove("Products");

            // ModelState'i manuel kontrol ediyoruz
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                ModelState.AddModelError("Name", "Kategori adı gereklidir.");
                Console.WriteLine("HATA: Kategori adı boş!");
            }

            if (ModelState.IsValid)
            {
                Console.WriteLine("ModelState geçerli!");

                // Kategori adı kontrolü
                if (await _categoryRepository.CategoryExistsAsync(category.Name))
                {
                    ModelState.AddModelError("Name", "Bu kategori zaten mevcut.");
                    Console.WriteLine("HATA: Kategori zaten mevcut!");
                    return View(category);
                }

                try
                {
                    Console.WriteLine("Kategori ekleniyor...");
                    await _categoryRepository.AddAsync(category);
                    Console.WriteLine("Kategori repository'e eklendi!");

                    await _categoryRepository.SaveAsync();
                    Console.WriteLine("Database kaydedildi!");

                    TempData["Success"] = "Kategori başarıyla eklendi!";
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    Console.WriteLine($"HATA: {ex.Message}");
                    ModelState.AddModelError("", "Kategori eklenirken bir hata oluştu: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("ModelState geçersiz! Hatalar:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($" - {error.ErrorMessage}");
                }
            }

            Console.WriteLine("=== KATEGORİ CREATE BAŞARISIZ ===");
            return View(category);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            // GEREKSİZ MODELSTATE HATALARINI TEMİZLEYELİM
            ModelState.Remove("Products");

            // ModelState'i manuel kontrol ediyoruz
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                ModelState.AddModelError("Name", "Kategori adı gereklidir.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _categoryRepository.Update(category);
                    await _categoryRepository.SaveAsync();

                    TempData["Success"] = "Kategori başarıyla güncellendi!";
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", "Kategori güncellenirken bir hata oluştu: " + ex.Message);
                }
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return NotFound();
                }

                _categoryRepository.Remove(category);
                await _categoryRepository.SaveAsync();

                TempData["Success"] = "Kategori başarıyla silindi!";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = "Kategori silinirken bir hata oluştu: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
