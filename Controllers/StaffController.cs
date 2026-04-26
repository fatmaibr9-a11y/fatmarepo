using Assigment.Models;
using Assigment.Reprosatry.Interface;
using Assigment.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assigment.Controllers
{
    public class StaffController : Controller
    {
        private readonly IStaff staffs;
        private readonly IUser user;
        public StaffController(IStaff staffs, IUser user )
        {
            this.staffs = staffs;
            this.user = user;
        }
        // GET: StaffController
        public ActionResult Index()
        {
            var s = staffs.GetAll();
            return View(s);
        }

        // GET: StaffController/Details/5
        public ActionResult Details(int id)
        {
            var s = staffs.GetById(id);
            return View(s);
        }

        // GET: StaffController/Create
        public ActionResult Create()
        {
            var s = new StaffVm()
            {
                users = user.GetAll().Where(s => s.Role == "Admin").ToList()
            };
            return View(s);
        }

        // POST: StaffController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StaffVm staff)
        {
            var s = new Staff()
            {
                status = staff.status,
                JobTitle = staff.JobTitle,
                Phone = staff.Phone,
                Name = staff.Name,
                StaffId = staff.StaffId,
                UserId = staff.UserId,
                orders = staff.orders,
            };
            staffs.Create(s);
            return RedirectToAction("Index");
        }

        // GET: StaffController/Edit/5
        public ActionResult Edit(int id)
        {
            var i = staffs.GetById(id);
            var s = new StaffVm()
            {
                status = i.status,
                JobTitle = i.JobTitle,
                Phone = i.Phone,
                Name = i.Name,
                StaffId = i.StaffId,
                UserId = i.UserId,
                orders = i.orders,
                users = user.GetAll()
            };
            return View(s);
        }

        // POST: StaffController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, StaffVm staff)
        {
            var s = new Staff()
            {
                status = staff.status,
                JobTitle = staff.JobTitle,
                Phone = staff.Phone,
                Name = staff.Name,
                StaffId = staff.StaffId,
                UserId = staff.UserId,
                orders = staff.orders,
                
            };
            staffs.Update(s);
            return RedirectToAction("Index");
        }

        // GET: StaffController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: StaffController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
          staffs.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
