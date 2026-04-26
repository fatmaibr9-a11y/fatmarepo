using Assigment.Models;
using Assigment.Reprosatry.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assigment.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser user;
        public UserController(IUser user)
        {
            this.user = user;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var s = user.GetAll();
            return View(s);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var s = user.GetById(id);
            return View(s);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User users)
        {
            user.Create(users);
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = user.GetById(id);
            return View(s);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, User users)
        {
            user.Update(users);
            return RedirectToAction("Index");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            user.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
