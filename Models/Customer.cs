using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblCustomer")]
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Họ tên khách hàng không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên khách hàng không được vượt quá 100 ký tự!")]
        [Display(Name = "Họ tên khách hàng")]
        public string FullName { get; set; }

        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự!")]
        [Display(Name = "Số điện thoại")]
        [RegularExpression(@"^[0-9+\-\s()]*$", ErrorMessage = "Số điện thoại không hợp lệ!")]
        public string? Phone { get; set; }

        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự!")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng!")]
        public string? Email { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Điểm tích lũy phải lớn hơn hoặc bằng 0!")]
        [Display(Name = "Điểm tích lũy")]
        public int Points { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation
        [ValidateNever]
         public Business Business { get; set; }
    }
}