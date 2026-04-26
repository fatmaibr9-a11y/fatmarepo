using Assigment.Models;
using Assigment.Reprosatry.Interface;

namespace Assigment.Reprosatry.Repo
{
    public class UserRepo:IUser
    {
        private readonly AppDbContext app;
        public UserRepo(AppDbContext app)
        {
            this.app = app;
        }
        public void Create(User user)
        {
            app.users.Add(user);
            app.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = app.users.Find(id);
            app.users.Remove(s);
            app.SaveChanges();
        }

        public List<User> GetAll() => app.users.ToList();


        public User GetById(int id) => app.users.Find(id);


        public void Update(User user)
        {
            app.users.Update(user);
            app.SaveChanges();
        }
    }
}
