using Assigment.Models;
using System.ComponentModel.DataAnnotations;

namespace Assigment.ViewModel
{
    public class FoodItemVm
    {
        
        public int FoodItemId { get; set; }
       
        public string Name { get; set; }
        
        public Double Price { get; set; }
      
        public string Category { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }

        public List<Order> orders { get; set; } = new List<Order>();
        public List<User> users { get; set; } = new List<User>();
    }
}
