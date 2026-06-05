using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCD04.Models;

namespace MVCD04.Controllers
{
    public class DepartmentController : Controller
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(MyDB.db.Departments.ToList());
        }

        [HttpGet]
        public IActionResult Add()
        {

            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Add(clsDepartment Department)
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var checkDepartmentExist=MyDB.db.Departments.FirstOrDefault(d => d.Name== Department.Name);

            if (checkDepartmentExist != null)
            {
                ModelState.AddModelError("", "This Department is Already Exist");
                return View();
            }

            if (Department != null && ModelState.IsValid)
            {
                MyDB.db.Departments.Add(Department);

                MyDB.db.SaveChanges();

                return RedirectToAction("GetAll");
            }
            else
            {
                return View();
            }
           

        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

          
            var Department = MyDB.db.Departments.Find(id);
            if (Department == null)
            {
                return RedirectToAction("GetAll");
            }
            return View(Department);
        }


        [HttpPost]
        public IActionResult Edit(clsDepartment department)
        {

            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                var nsd = MyDB.db.Departments.Find(department.Id);
                nsd.Name = department.Name;
                MyDB.db.SaveChanges();

                return RedirectToAction("GetAll");
            }
            else
            {

                return View();
            }
        }


        [HttpGet]
        public IActionResult DeleteView(int id)
        {

            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var d = MyDB.db.Departments.FirstOrDefault(s => s.Id == id);
            return View(d);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var d = MyDB.db.Departments.Find(id);
            MyDB.db.Departments.Remove(d);
            MyDB.db.SaveChanges();

            return RedirectToAction("GetAll");
        }


        [HttpGet]
        public IActionResult Details(int id)
        {

            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var d = MyDB.db.Departments.Include( d => d.Students).FirstOrDefault(s => s.Id == id);

            return View(d);
        }

    }
}
