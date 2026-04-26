using Assigment.Models;

namespace Assigment.Reprosatry.Interface
{
    public interface IFoodItem
    {
        List<FoodItem> GetAll();
        void Update(FoodItem food);
        FoodItem GetById(int id);
        void Create(FoodItem food);
        void Delete(int id);
    }
}
