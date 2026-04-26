using Assigment.Models;
using Assigment.Reprosatry.Interface;
using Assigment.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Packaging.Signing;

namespace Assigment.Controllers
{
    public class FoodItemController : Controller
    {
        private readonly IFoodItem foodItem;
        private readonly IUser user;
        public FoodItemController(IFoodItem foodItem, IUser user)
        {
            this.foodItem = foodItem;
            this.user = user;
        }
        // GET: FoodItemController
        public ActionResult Index()
        {
            var s = foodItem.GetAll();
            return View(s);
        }

        // GET: FoodItemController/Details/5
        public ActionResult Details(int id)
        {
            var s = user.GetById(id);
            return View(s);
        }

        // GET: FoodItemController/Create
        public ActionResult Create()
        {
            var s = new FoodItemVm()
            {
                users = user.GetAll().ToList(),
            };
            return View(s);
        }

        // POST: FoodItemController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoodItemVm foods)
        {
            var s = new FoodItem() {
            
             Category = foods.Category,
             FoodItemId= foods.FoodItemId,
             Name= foods.Name,
             Price= foods.Price,
             UserId = foods.UserId,
            };
            foodItem.Create(s);
            return RedirectToAction("Index");
        }

        // GET: FoodItemController/Edit/5
        public ActionResult Edit(int id)
        {
            var i = foodItem.GetById(id);
            var s = new FoodItemVm()
            {

                Category = i.Category,
                FoodItemId = i.FoodItemId,
                Name = i.Name,
                Price = i.Price,
                UserId = i.UserId,
                users= user.GetAll(),
            };
            return View(s);
        }

        // POST: FoodItemController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, FoodItemVm foodItems)
        {
          
            var s = new FoodItem()
            {
                Category = foodItems.Category,
                FoodItemId = foodItems.FoodItemId,
                Name = foodItems.Name,
                Price = foodItems.Price,
                UserId = foodItems.UserId,
            };
            foodItem.Update(s);
            return RedirectToAction("Index");
        }

        // GET: FoodItemController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: FoodItemController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            foodItem.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
