using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [Range(9, int.MaxValue)]
        public string Password { get; set; }
        [Required]
        [MinLength(11)]
        [MaxLength(11)]
        public string Phone { get; set; }
        public string Role { get; set; }


        public List<Staff> Staffs { get; set; } = new List<Staff>();
        public List<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
        public List<Order> Orders { get; set; } = new List<Order>();

    }
}
