using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace u24782646_HW03.Models
{
    [Table("customers", Schema = "sales")]
    public class Customer
    {
        [Key]
        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Required, Column("first_name"), StringLength(255)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required, Column("last_name"), StringLength(255)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Column("phone"), StringLength(25)]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Required, Column("email"), StringLength(255), EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Column("street"), StringLength(255)]
        public string Street { get; set; }

        [Column("city"), StringLength(50)]
        public string City { get; set; }

        [Column("state"), StringLength(25)]
        public string State { get; set; }

        [Column("zip_code"), StringLength(5)]
        [Display(Name = "Zip Code")]
        public string ZipCode { get; set; }
    }
}