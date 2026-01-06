using System.ComponentModel.DataAnnotations;

namespace PropertyManagementSystem.Models
{
    public class Property
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "buyer name is required")]
        public string BuyerName { get; set; } 

        [Required(ErrorMessage = "buyer cnic is required")]
        public long? BuyerCNIC { get; set; }

        [Required(ErrorMessage = "property name is required")]
        public string PropertyName { get; set; }

        [Required(ErrorMessage = "location is required")]
        public string Location { get; set; }

        [Required(ErrorMessage = "price is required")]
        public int? Price { get; set; }

        [Required(ErrorMessage = "area size is required")]
        public int? AreaSizeSqFt { get; set; }

        [Required(ErrorMessage = "property type is required")]
        public string PropertyType { get; set; } // House, Plot, Shop etc.

        [Required(ErrorMessage = "bedrooms is required")]
        public int? Bedrooms { get; set; }

        [Required(ErrorMessage = "bathrooms is required")]
        public  int? Bathrooms { get; set; }

        [Required(ErrorMessage = "purchase date is required")]
        public DateOnly? PurchaseDate { get; set; }

        [Required(ErrorMessage = "description is required")]
        public string Description { get; set; }
    }
}
