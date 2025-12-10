using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblProduct")]
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required(ErrorMessage ="Tên mặt hàng không được để trống!")]
        [Length(0,100,ErrorMessage ="Độ dài tên không được quá 100 kí tự!")]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Giá bán mặt hàng không được để trống!")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá bán")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giảm giá phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giảm giá (%)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal DiscountPercent { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Số lượng tồn kho phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Tồn kho hiện tại")]
        public int CurrentStock { get; set; }

        [Required(ErrorMessage ="Mô tả sản phẩm không được để trống!")]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Required(ErrorMessage ="Đường link ảnh không được để trống!")]
        [Display(Name = "Ảnh sản phẩm")]
        public string ImageURL { get; set; }

        [ForeignKey("Category")]
        [Required(ErrorMessage = "Mã loại hàng không được để trống!")]
        [Display(Name = "Mã danh mục")]
        public int CategoryID { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation
        [ValidateNever]
        public Category Category { get; set; }
        [ValidateNever]
        public ICollection<OrderDetail> OrderDetails { get; set; }
        [ValidateNever]
        public ICollection<StockEntryDetail> StockEntryDetails { get; set; }
        [ValidateNever]
        public ICollection<InventoryAdjustment> InventoryAdjustments { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}
