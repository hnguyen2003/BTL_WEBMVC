using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblRole")]
    public class Role
    {
        [Key]
        [Display(Name = "Mã quyền")]
        public int RoleID { get; set; }

        [Required(ErrorMessage = "Tên quyền không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên quyền không được vượt quá 50 ký tự!")]
        [Display(Name = "Tên quyền")]
        public string RoleName { get; set; }

        [StringLength(255, ErrorMessage = "Mô tả không được vượt quá 255 ký tự!")]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation
        [ValidateNever]
        public ICollection<User>? Users { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}
