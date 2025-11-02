using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace u24782646_HW03.Models
{
    [Table("brands", Schema = "production")]
    public class Brand
    {
        [Key]
        [Column("brand_id")]
        public int BrandId { get; set; }

        [Required, Column("brand_name"), StringLength(255)]
        [Display(Name = "Brand")]
        public string BrandName { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}