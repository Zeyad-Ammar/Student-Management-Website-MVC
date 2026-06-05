using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCD04.Models;

namespace MVCD04.Controllers
{
    public class StudentController : Controller
    {

        [HttpGet]
        public IActionResult GetAll()
        {
            if(CurrentUser.curUser == null)
            {
                return RedirectToAction("Index","Home");
            }

            return View(MyDB.db.Students.Include(e=> e.Department).ToList());
        }


        [HttpGet]
        public IActionResult Add()
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.DepartmentsName=new SelectList(MyDB.db.Departments,"Id","Name");
            return View();
        }

        [HttpPost]
        public IActionResult Add(clsStudent student)
        {

            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var checkEmailExist = MyDB.db.Students.FirstOrDefault(s => s.Email == student.Email);

            if (checkEmailExist != null)
            {
                ViewBag.DepartmentsName = new SelectList(MyDB.db.Departments, "Id", "Name");
                ModelState.AddModelError("", "Email already Exist");
                return View();
            }

            ModelState.Remove("Department");
            if (student != null && ModelState.IsValid)
            {
                MyDB.db.Students.Add(student);
                MyDB.db.SaveChanges();
                return RedirectToAction("GetAll");
            }
            else
            {
                ViewBag.DepartmentsName = new SelectList(MyDB.db.Departments, "Id", "Name");
                ModelState.AddModelError("", "All Fields Required");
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

            var student = MyDB.db.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return RedirectToAction("GetAll");
            }

            ViewBag.DepartmentsName = new SelectList(MyDB.db.Departments, "Id", "Name");
            return View(student);
        }


        [HttpPost]
        public IActionResult Edit(clsStudent student)
        {

            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.Remove("Department");
            if (ModelState.IsValid)
            {
                var nsd = MyDB.db.Students.Find(student.Id);
                nsd.Name = student.Name;
                nsd.Age = student.Age;
                nsd.Address = student.Address;
                nsd.Phone = student.Phone;
                nsd.Email = student.Email;
                nsd.Password = student.Password;
                nsd.ConfirmPassword = student.ConfirmPassword;
                nsd.DepartmentId = student.DepartmentId;

                MyDB.db.SaveChanges();

                return RedirectToAction("GetAll");
            }
            else
            {
                ModelState.AddModelError("", "All Fields Required");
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

            var s = MyDB.db.Students.FirstOrDefault(s => s.Id == id);
            return View(s);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var s = MyDB.db.Students.Find(id);
            MyDB.db.Students.Remove(s);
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

            var student = MyDB.db.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);

            return View(student);
        }

    }
}
