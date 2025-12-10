using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblSupplier")]
    public class Supplier
    {
        [Key]
        [Display(Name = "Mã nhà cung cấp")]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống!")]
        [StringLength(100, ErrorMessage = "Tên nhà cung cấp không được vượt quá 100 ký tự!")]
        [Display(Name = "Tên nhà cung cấp")]
        public string Name { get; set; }

        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự!")]
        [Display(Name = "Số điện thoại")]
        [RegularExpression(@"^\+?\d{0,15}$", ErrorMessage = "Số điện thoại không hợp lệ!")]
        public string? Phone { get; set; }

        [StringLength(255, ErrorMessage = "Địa chỉ không được vượt quá 255 ký tự!")]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự!")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ!")]
        [Display(Name = "Email")]
        public string? Email { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation
        [ValidateNever]
        public ICollection<StockEntry>? StockEntries { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}
