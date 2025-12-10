using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblOrder")]
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        [Required(ErrorMessage = "Ngày đặt hàng không được để trống!")]
        [Display(Name = "Ngày đặt hàng")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Tổng tiền không được để trống!")]
        [Range(0, double.MaxValue, ErrorMessage = "Tổng tiền phải lớn hơn hoặc bằng 0!")]
        [Display(Name = "Tổng tiền")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Thành tiền sau giảm giá không được để trống!")]
        [Range(0, double.MaxValue, ErrorMessage = "Thành tiền sau giảm giá phải lớn hơn hoặc bằng 0!")]
        [Display(Name = "Thành tiền sau giảm giá")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal FinalAmount { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhân viên bán!")]
        [ForeignKey("User")]
        [Display(Name = "Nhân viên bán")]
        public int UserID { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation
        [ValidateNever]
        public User User { get; set; }
        [ValidateNever]
        public ICollection<OrderDetail> OrderDetail { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}