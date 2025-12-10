using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblStockEntry")]
    public class StockEntry
    {
        [Key]
        [Display(Name = "Mã phiếu nhập")]
        public int StockEntryID { get; set; }

        [Required(ErrorMessage = "Ngày nhập hàng không được để trống!")]
        [Display(Name = "Ngày nhập hàng")]
        public DateTime EntryDate { get; set; } = DateTime.Now;

        [Length(0, 255, ErrorMessage = "Ghi chú không được vượt quá 255 ký tự!")]
        [Display(Name = "Ghi chú")]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "Nhà cung cấp không được để trống!")]
        [ForeignKey("Supplier")]
        [Display(Name = "Nhà cung cấp")]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Người nhập không được để trống!")]
        [ForeignKey("User")]
        [Display(Name = "Người nhập")]
        public int UserID { get; set; }

        [Display(Name = "Đã phê duyệt")]
        public bool IsApproved { get; set; } = false;
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation 
        [ValidateNever]
        public Supplier? Supplier { get; set; }

        [ValidateNever]
        public User? User { get; set; }

        [ValidateNever]
        public ICollection<StockEntryDetail>? StockEntryDetails { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}
