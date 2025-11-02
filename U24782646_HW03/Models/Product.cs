using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace u24782646_HW03.Models
{
    [Table("products", Schema = "production")]
    public class Product
    {
        [Key]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Required, Column("product_name"), StringLength(255)]
        [Display(Name = "Product")]
        public string ProductName { get; set; }

        [Column("brand_id"), Required]
        [Display(Name = "Brand")]
        public int BrandId { get; set; }

        [Column("category_id"), Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Column("model_year"), Required]
        [Display(Name = "Model Year")]
        public short ModelYear { get; set; }

        [Column("list_price"), Required, DataType(DataType.Currency)]
        [Display(Name = "List Price")]
        public decimal ListPrice { get; set; }

        [ForeignKey(nameof(BrandId))]
        public virtual Brand Brand { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }
    }
}