using Assigment.Models;
using Assigment.Reprosatry.Interface;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Reprosatry.Repo
{
    public class FoodItemRepo : IFoodItem
    {
        private readonly AppDbContext app;
        public FoodItemRepo(AppDbContext app)
        {
            this.app = app;
        }
        public void Create(FoodItem food)
        {
           app.foodItems.Add(food);
           app.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = app.foodItems.Find(id);
            app.foodItems.Remove(s);
            app.SaveChanges();
        }

        public List<FoodItem> GetAll() => app.foodItems.Include(s => s.user).ToList();
        

        public FoodItem GetById(int id) => app.foodItems.Find(id);


        public void Update(FoodItem food)
        {
            app.foodItems.Update(food);
            app.SaveChanges();
        }
    }
}
