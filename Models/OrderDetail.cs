using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblOrderDetail")]
    public class OrderDetail
    {
        [Key]
        public int OrderDetailID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn đơn hàng!")]
        [ForeignKey("Order")]
        [Display(Name = "Đơn hàng")]
        public int OrderID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm!")]
        [ForeignKey("Product")]
        [Display(Name = "Sản phẩm")]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống!")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 1!")]
        [Display(Name = "Số lượng")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Đơn giá không được để trống!")]
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá phải lớn hơn hoặc bằng 0!")]
        [Display(Name = "Đơn giá")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal UnitPrice { get; set; }

        [Required(ErrorMessage = "Giảm giá không được để trống!")]
        [Range(0, 100, ErrorMessage = "Giảm giá phải từ 0 đến 100%!")]
        [Display(Name = "Giảm giá (%)")]
        [Column(TypeName = "decimal(5,2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal Discount { get; set; }

        // Navigation
        [ValidateNever]
        public Order Order { get; set; }
        [ValidateNever]
        public Product Product { get; set; }
    }
}