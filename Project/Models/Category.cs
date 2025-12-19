using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SecondHandTrade.Models
{
    /// <summary>
    /// Sistem içerisindeki ürün kategorilerini temsil eder.
    /// Bu sınıf EF Core tarafından takip edilen bir entity modelidir.
    /// </summary>
    public class Category
    {
        // codefirst yaklaşımları
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        // Navigation Property - Koleksiyon ilişkisi
        // Nullable olarak tanımlanmıştır, EF tarafından otomatik yönetilir.
        public virtual ICollection<Product>? Products { get; set; }
    }
}
