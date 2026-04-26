using Assigment.Models;
using Assigment.Reprosatry.Interface;
using Microsoft.EntityFrameworkCore;

namespace Assigment.Reprosatry.Repo
{
    public class StaffRepo:IStaff
    {
        private readonly AppDbContext app;
        public StaffRepo(AppDbContext app)
        {
            this.app = app;
        }
        public void Create(Staff staff)
        {
            app.staffs.Add(staff);
            app.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = app.staffs.Find(id);
            app.staffs.Remove(s);
            app.SaveChanges();
        }

        public List<Staff> GetAll() => app.staffs.Include(s=>s.user).ToList();


        public Staff GetById(int id) => app.staffs.Find(id);


        public void Update(Staff staff)
        {
            app.staffs.Update(staff);
            app.SaveChanges();
        }
    }


}
