using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
﻿using Microsoft.AspNetCore.Mvc;
using SecondHandTrade.Models;
using SecondHandTrade.Repositories;
using SecondHandTrade.Services;
using SecondHandTrade.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SecondHandTrade.Controllers
{
    // Kullanıcıya ait ürün işlemlerini yöneten controller
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IImageService _imageService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IImageService imageService,
            UserManager<ApplicationUser> userManager)
        {
            // Güvenlik ve stabilite açısından null-check eklenmiştir
            _ = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _ = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _ = imageService ?? throw new ArgumentNullException(nameof(imageService));
            _ = userManager ?? throw new ArgumentNullException(nameof(userManager));

            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _imageService = imageService;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyProducts()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["Error"] = "Kullanıcı bilgisi bulunamadı. Lütfen tekrar giriş yapın.";
                    return View(Enumerable.Empty<Product>());
                }

                var products = await _productRepository.GetProductsByUserIdAsync(userId);
                return View(products);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ürünler yüklenirken hata oluştu: {ex.Message}";
                return View(Enumerable.Empty<Product>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync();
                var viewModel = new ProductViewModel
                {
                    Categories = categories
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Kategoriler yüklenirken hata oluştu: {ex.Message}";
                return View(new ProductViewModel());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel viewModel)
        {
            Console.WriteLine("Create POST action called");
            Console.WriteLine($"ModelState IsValid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Error: {error.ErrorMessage}");
                }

                viewModel.Categories = await _categoryRepository.GetAllAsync();
                return View(viewModel);
            }

            try
            {
                var product = new Product
                {
                    Title = viewModel.Title,
                    Description = viewModel.Description,
                    Price = viewModel.Price,
                    CategoryId = viewModel.CategoryId,
                    UserId = _userManager.GetUserId(User)
                };

                Console.WriteLine($"Product created: {product.Title}, Price: {product.Price}, Category: {product.CategoryId}");

                if (viewModel.ImageFile != null)
                {
                    Console.WriteLine("Image file detected");
                    product.ImagePath = await _imageService.SaveImageAsync(viewModel.ImageFile);
                }

                await _productRepository.AddAsync(product);
                await _productRepository.SaveAsync();

                TempData["Success"] = "Ürün başarıyla eklendi!";
                return RedirectToAction(nameof(MyProducts));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                ModelState.AddModelError("", "Ürün eklenirken bir hata oluştu: " + ex.Message);
                viewModel.Categories = await _categoryRepository.GetAllAsync();
                return View(viewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    TempData["Error"] = "Ürün bulunamadı.";
                    return RedirectToAction(nameof(MyProducts));
                }

                var userId = _userManager.GetUserId(User);
                if (product.UserId != userId)
                {
                    TempData["Error"] = "Bu ürünü düzenleme yetkiniz yok.";
                    return RedirectToAction(nameof(MyProducts));
                }

                var categories = await _categoryRepository.GetAllAsync();
                var viewModel = new ProductViewModel
                {
                    Id = product.Id,
                    Title = product.Title,
                    Description = product.Description,
                    Price = product.Price,
                    CategoryId = product.CategoryId,
                    ImagePath = product.ImagePath,
                    Categories = categories
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ürün yüklenirken hata oluştu: {ex.Message}";
                return RedirectToAction(nameof(MyProducts));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel viewModel)
        {
            Console.WriteLine($"Edit POST metodu çağrıldı, ID: {id}");
            Console.WriteLine($"ModelState IsValid: {ModelState.IsValid}");

            if (id != viewModel.Id)
            {
                TempData["Error"] = "Geçersiz ürün ID'si.";
                return RedirectToAction(nameof(MyProducts));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var product = await _productRepository.GetByIdAsync(id);
                    if (product == null)
                    {
                        TempData["Error"] = "Ürün bulunamadı.";
                        return RedirectToAction(nameof(MyProducts));
                    }

                    var userId = _userManager.GetUserId(User);
                    if (product.UserId != userId)
                    {
                        TempData["Error"] = "Bu ürünü düzenleme yetkiniz yok.";
                        return RedirectToAction(nameof(MyProducts));
                    }

                    product.Title = viewModel.Title;
                    product.Description = viewModel.Description;
                    product.Price = viewModel.Price;
                    product.CategoryId = viewModel.CategoryId;
                    product.UpdatedDate = DateTime.Now;

                    if (viewModel.ImageFile != null && viewModel.ImageFile.Length > 0)
                    {
                        Console.WriteLine("Yeni resim yükleniyor...");
                        if (!string.IsNullOrEmpty(product.ImagePath))
                        {
                            _imageService.DeleteImage(product.ImagePath);
                        }
                        product.ImagePath = await _imageService.SaveImageAsync(viewModel.ImageFile);
                        Console.WriteLine($"Yeni resim yolu: {product.ImagePath}");
                    }

                    _productRepository.Update(product);
                    await _productRepository.SaveAsync();

                    TempData["Success"] = "Ürün başarıyla güncellendi!";
                    return RedirectToAction(nameof(MyProducts));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HATA: {ex.Message}");
                    TempData["Error"] = $"Ürün güncellenirken bir hata oluştu: {ex.Message}";
                    viewModel.Categories = await _categoryRepository.GetAllAsync();
                    return View(viewModel);
                }
            }
            else
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"ModelState Error: {error.ErrorMessage}");
                }
            }

            viewModel.Categories = await _categoryRepository.GetAllAsync();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    TempData["Error"] = "Ürün bulunamadı.";
                    return RedirectToAction(nameof(MyProducts));
                }

                var userId = _userManager.GetUserId(User);
                if (product.UserId != userId)
                {
                    TempData["Error"] = "Bu ürünü silme yetkiniz yok.";
                    return RedirectToAction(nameof(MyProducts));
                }

                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    _imageService.DeleteImage(product.ImagePath);
                }

                _productRepository.Remove(product);
                await _productRepository.SaveAsync();

                TempData["Success"] = "Ürün başarıyla silindi!";
                return RedirectToAction(nameof(MyProducts));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Ürün silinirken bir hata oluştu: {ex.Message}";
                return RedirectToAction(nameof(MyProducts));
            }
        }
    }
}
