using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblUser")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Mã nhân viên")]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự!")]
        [Display(Name = "Họ tên nhân viên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự!")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [StringLength(255)]
        [Display(Name = "Mật khẩu (hash)")]
        public string PasswordHash { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ!")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự!")]
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [Display(Name = "Trạng thái hoạt động")]
        public bool IsActive { get; set; } = true;

        [ForeignKey("Role")]
        [Display(Name = "Mã quyền")]
        public int RoleID { get; set; }

        [ForeignKey("Admin")]
        [Display(Name = "Mã quản trị viên")]
        public int AdminID { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        //NAVIGATION

        [ValidateNever]
        public Role Role { get; set; }

        [ValidateNever]
        public Admin Admin { get; set; }  // liên kết tới người quản trị tạo ra nhân viên này

        [ValidateNever]
        public ICollection<Order>? Orders { get; set; }

        [ValidateNever]
        public ICollection<StockEntry>? StockEntries { get; set; }

        [ValidateNever]
        public ICollection<InventoryAdjustment>? InventoryAdjustments { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}
