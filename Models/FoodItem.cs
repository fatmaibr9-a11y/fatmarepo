using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public Double Price { get; set; }
        [Required]
        public string Category { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }
         
        public List<Order> orders { get; set; }= new List<Order>();
    }
}
