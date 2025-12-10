using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{ 
    [Table("tblAdmin")]
    public class Admin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Mã Admin")]
        public int AdminID { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự!")]
        [Display(Name = "Họ tên đầy đủ")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự!")]
        [Display(Name = "Tên đăng nhập")]
        public string Adminname { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [StringLength(255)]
        [Display(Name = "Mật khẩu (đã mã hóa)")]
        public string PasswordHash { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ!")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự!")]
        [Display(Name = "Số điện thoại")]
        public string? Phone { get; set; }

        [Display(Name = "Trạng thái hoạt động")]
        public bool IsActive { get; set; } = true;

        [ForeignKey("Business")]
        [Display(Name = "Doanh nghiệp quản lý")]
        public int BusinessID { get; set; }



        // 🔗 Navigation
        [ValidateNever]
        public Business Business { get; set; }
        [ValidateNever]
        public ICollection<User>? Users { get; set; }
    }
}
