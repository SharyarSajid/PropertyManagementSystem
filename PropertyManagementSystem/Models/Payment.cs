using System.ComponentModel.DataAnnotations;

namespace PropertyManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "buyer name is required")]
        public string BuyerName { get; set; }

        [Required(ErrorMessage = "buyer cnic is required")]
        public long? BuyerCNIC { get; set; }

        [Required(ErrorMessage = "total amount is required")]
        public int? TotalAmount { get; set; }

        [Required(ErrorMessage = "payment method is required")]
        public string PaymentMethod { get; set; }

        public string? Reference { get; set; }

        [Required(ErrorMessage = "payment date is required")]
        public DateOnly? PaymentDate { get; set; }

        
        public string? UploadedDocumentPath { get; set; } 


    }
}
