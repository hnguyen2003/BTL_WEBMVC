using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblStockEntryDetail")]
    public class StockEntryDetail
    {
        [Key]
        [Display(Name = "Mã chi tiết phiếu nhập")]
        public int StockEntryDetailID { get; set; }

        [Required(ErrorMessage = "Phiếu nhập không được để trống!")]
        [ForeignKey("StockEntry")]
        [Display(Name = "Mã phiếu nhập")]
        public int StockEntryID { get; set; }

        [Required(ErrorMessage = "Sản phẩm không được để trống!")]
        [ForeignKey("Product")]
        [Display(Name = "Mã sản phẩm")]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống!")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 1!")]
        [Display(Name = "Số lượng nhập")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Giá nhập không được để trống!")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0!")]
        [Display(Name = "Giá nhập")]
        public decimal CostPrice { get; set; }

        // ========== Navigation Properties ==========
        [ValidateNever]
        public StockEntry? StockEntry { get; set; }

        [ValidateNever]
        public Product? Product { get; set; }
    }
}
