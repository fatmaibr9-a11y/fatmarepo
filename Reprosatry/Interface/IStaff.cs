using Assigment.Models;

namespace Assigment.Reprosatry.Interface
{
    public interface IStaff
    {
        List<Staff> GetAll();
        void Update(Staff Staff);
        Staff GetById(int id);
        void Create(Staff Staff);
        void Delete(int id);

    }
}
