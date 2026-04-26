using Assigment.Models;
using Assigment.Reprosatry.Interface;
using Assigment.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assigment.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrder orders;
        private readonly IFoodItem foodItem;
        private readonly IUser user;
        private readonly IStaff staff;
       
        public OrderController(IOrder orders, IFoodItem foodItem, IUser user, IStaff staff)
        {
            this.orders = orders;
            this.foodItem = foodItem;
            this.user = user;
            this.staff = staff;
        }



        // GET: OrderController
        public ActionResult Index(int ? id)
        {
            var s = orders.Search(id);
            return View(s);
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            var s = orders.GetById(id);
            return View(s);
        }

        // GET: OrderController/Create
        public ActionResult Create()
        {
            var s = new OrderVm()
            {
                users= user.GetAll(),
                staffs= staff.GetAll(),
                FoodItems=foodItem.GetAll(),
            };
                
             return View(s);

        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderVm order)
        {
            var s = new Order() { 
             
                Name = order.Name,
                TotalPrice = order.TotalPrice,
                FoodItemId = order.FoodItemId,
                StaffId = order.StaffId,
                UserId = order.UserId,
                OrderDate = order.OrderDate,
                OrderId = order.OrderId,
                Status = order.Status,
            
            };
            orders.Create(s);
            return RedirectToAction("Index");

        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            var i = orders.GetById(id);
            var s = new OrderVm() {
            
            StaffId= i.StaffId,
            Name = i.Name,
            FoodItemId= i.FoodItemId,
            TotalPrice= i.TotalPrice,
            Status = i.Status,
            UserId= i.UserId,
            OrderId = i.OrderId,
                users = user.GetAll(),
                staffs = staff.GetAll(),
                FoodItems =foodItem.GetAll(),
            };
            return View(s);
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Order order)
        {
            var i = orders.GetById(id);
            var s = new Order()
            {

                StaffId = i.StaffId,
                Name = i.Name,
                FoodItemId = i.FoodItemId,
                TotalPrice = i.TotalPrice,
                Status = i.Status,
                UserId = i.UserId,
                OrderId = i.OrderId,

            };
           
            orders.Update(s);
            return RedirectToAction("Index");
        }

        // GET: OrderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: OrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
           orders.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
