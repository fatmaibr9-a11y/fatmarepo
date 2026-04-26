using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public DateOnly OrderDate { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int TotalPrice { get; set; }
        [Required]
        public string Status { get; set; }
        public Staff staff { get; set; }
        public int StaffId { get; set; }

        public FoodItem fooditem { get; set; }
        public int FoodItemId { get; set; }

        public User user { get; set; }
        public int UserId { get; set; }
    }
}
