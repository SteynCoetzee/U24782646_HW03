using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace u24782646_HW03.Models
{
    [Table("staffs", Schema = "sales")]
    public class Staff
    {
        [Key]
        [Column("staff_id")]
        public int StaffId { get; set; }

        [Required, Column("first_name"), StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required, Column("last_name"), StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required, Column("email"), StringLength(255), EmailAddress]
        public string Email { get; set; }

        [Column("phone"), StringLength(25)]
        public string Phone { get; set; }

        [Required, Column("active")]
        [Display(Name = "Active")]
        public byte Active { get; set; } // 0/1

        [Required, Column("store_id")]
        [Display(Name = "Store Id")]
        public int StoreId { get; set; }

        [Column("manager_id")]
        [Display(Name = "Manager Id")]
        public int? ManagerId { get; set; }
    }
}