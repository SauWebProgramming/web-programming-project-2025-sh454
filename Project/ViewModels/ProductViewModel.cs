using Microsoft.AspNetCore.Http;
using SecondHandTrade.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SecondHandTrade.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün başlığı zorunludur.")]
        [StringLength(200, ErrorMessage = "Ürün başlığı en fazla 200 karakter olabilir.")]
        [Display(Name = "Ürün Başlığı")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        [Display(Name = "Fiyat")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Ürün Resmi")]
        public IFormFile ImageFile { get; set; }

        // BU ALANLARI NULLABLE YAPIYORUZ - ZORUNLU DEĞİL
        public string? ImagePath { get; set; }
        public IEnumerable<Category>? Categories { get; set; }
    }
}