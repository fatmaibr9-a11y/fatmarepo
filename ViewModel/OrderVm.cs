using Assigment.Models;
using System.ComponentModel.DataAnnotations;

namespace Assigment.ViewModel
{
    public class OrderVm
    {
        public int OrderId { get; set; }
       
        public string Name { get; set; }
       
        public DateOnly OrderDate { get; set; }
       
        public int TotalPrice { get; set; }
       
        public string Status { get; set; }
        public Staff staff { get; set; }
        public int StaffId { get; set; }

        public FoodItem fooditem { get; set; }
        public int FoodItemId { get; set; }

        public User user { get; set; }
        public int UserId { get; set; }

        public List<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
        public List<User> users { get; set; } = new List<User>();
        public List<Staff> staffs { get; set; } = new List<Staff>();
    }
}
