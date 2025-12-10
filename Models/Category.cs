using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblCategory")]
    public class Category
    {
        [Key]
        [Display(Name = "Mã danh mục")]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống!")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự!")]
        [Display(Name = "Tên danh mục")]
        public string CategoryName { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation
        [ValidateNever]
        public ICollection<Product>? Products { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}
