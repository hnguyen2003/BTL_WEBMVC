using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QuanLiCafeSaaS.Models
{
    [Table("tblBusiness")]
    public class Business
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Mã doanh nghiệp")]
        public int BusinessID { get; set; }

        [Required(ErrorMessage = "Tên doanh nghiệp không được để trống!")]
        [StringLength(100)]
        [Display(Name = "Tên doanh nghiệp")]
        public string BusinessName { get; set; }

        // NAVIGATION
        public ICollection<Admin>? Admins { get; set; }
    }
}