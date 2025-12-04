using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SecondHandTrade.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        // Navigation Property - BU SATIRI DEĞİŞTİRİYORUZ
        // Virtual ICollection'ı nullable yapıyoruz ve required attribute'ü kaldırıyoruz
        public virtual ICollection<Product>? Products { get; set; }
    }
}