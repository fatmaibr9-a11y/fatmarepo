using Assigment.Models;

namespace Assigment.Reprosatry.Interface
{
    public interface IUser
    {
        List<User> GetAll();
        void Update(User user);
        User GetById(int id);
        void Create(User user);
        void Delete(int id);
    }
}
