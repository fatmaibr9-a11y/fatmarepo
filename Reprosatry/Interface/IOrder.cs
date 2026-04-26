using Assigment.Models;

namespace Assigment.Reprosatry.Interface
{
    public interface IOrder
    {
        List<Order> GetAll();
        List<Order> Search(int ?id);
        void Update(Order order);
        Order GetById(int id);
        void Create(Order order);
        void Delete(int id);
    }
}
