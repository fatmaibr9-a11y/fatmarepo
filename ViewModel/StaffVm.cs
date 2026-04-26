using Assigment.Models;
using System.ComponentModel.DataAnnotations;

namespace Assigment.ViewModel
{
    public class StaffVm
    {
        public int StaffId { get; set; }
       
        public string Name { get; set; }
        
        public string JobTitle { get; set; }
     
        public string status { get; set; }
   
        public string Phone { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }

        public List<Order> orders { get; set; } = new List<Order>();
        public List<User> users { get; set; } = new List<User>();

    }
}
