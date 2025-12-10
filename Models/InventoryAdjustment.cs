using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblInventoryAdjustment")]
    public class InventoryAdjustment
    {
        [Key]
        public int AdjustmentID { get; set; }

        [Display(Name = "Ngày điều chỉnh")]
        public DateTime AdjustmentDate { get; set; } = DateTime.Now;

        [Display(Name = "Thay đổi tồn kho")]
        public int QuantityChange { get; set; }

        [StringLength(255)]
        [Display(Name = "Lý do điều chỉnh")]
        public string Reason { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }

        [ForeignKey("User")]
        public int UserID { get; set; }
        [ForeignKey("Business")]
        public int BusinessID { get; set; }

        // Navigation
        [ValidateNever]
        public Product Product { get; set; }
        [ValidateNever]
        public User User { get; set; }
        [ValidateNever]
        public Business Business { get; set; }
    }
}
