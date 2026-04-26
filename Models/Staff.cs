using System.ComponentModel.DataAnnotations;

namespace Assigment.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string JobTitle { get; set; }
        [Required]
        public string status { get; set; }
        [Required]
        [MinLength(11)]
        [MaxLength(11)]
        public string Phone { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }

        public List<Order> orders { get; set; } = new List<Order>();
    }
}
