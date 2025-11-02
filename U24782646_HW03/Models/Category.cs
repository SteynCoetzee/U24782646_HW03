using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace u24782646_HW03.Models
{
    [Table("categories", Schema = "production")]
    public class Category
    {
        [Key]
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Required, Column("category_name"), StringLength(255)]
        [Display(Name = "Category")]
        public string CategoryName { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}