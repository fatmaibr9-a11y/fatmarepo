using Assigment.Models;
using Assigment.Reprosatry.Interface;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Reprosatry.Repo
{
    public class OrderRepo:IOrder
    {
        private readonly AppDbContext app;
        public OrderRepo(AppDbContext app)
        {
            this.app = app;
        }
        public void Create(Order order)
        {
            app.orders.Add(order);
            app.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = app.orders.Find(id);
            app.orders.Remove(s);
            app.SaveChanges();
        }

        public List<Order> GetAll() => app.orders.Include(a=>a.staff).Include(a=>a.fooditem).Include(a=>a.user).ToList();


        public Order GetById(int id) => app.orders.Find(id);

        public List<Order> Search(int ?id)
        {
            var s = app.orders.ToList();
            if(id != null)
            {
                s = app.orders.Where(s => s.OrderId == id).ToList();
            }
            return s;
        }

        public void Update(Order order)
        {
            var existing = app.orders.FirstOrDefault(x => x.OrderId == order.OrderId);

            if (existing != null)
            {
                existing.OrderDate = order.OrderDate;
                existing.Status = order.Status;
                existing.TotalPrice = order.TotalPrice;
                existing.UserId = order.UserId;
                existing.StaffId = order.StaffId;
                existing.FoodItemId = order.FoodItemId;

                app.SaveChanges();
            }
        }
    }
}
