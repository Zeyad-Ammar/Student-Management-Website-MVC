using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCD04.Models;

namespace MVCD04.Controllers
{
    public class AdminController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        


        [HttpPost]
        public IActionResult Register(clsAdmin admin)
        {
            var checkEmailExist = MyDB.db.Admins.FirstOrDefault(a => a.Email == admin.Email);

            if (checkEmailExist != null)
            {
                ModelState.AddModelError("", "Email already Exist");
                return View();
            }

            if (admin != null && ModelState.IsValid)
            {
                MyDB.db.Admins.Add(admin);
                MyDB.db.SaveChanges();
                return RedirectToAction("LogIn");
            }
            else
            {
                ModelState.AddModelError("", "All Fields Required");
                return View();
            }


             
        }

        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }


        [HttpPost]
        public IActionResult LogIn(clsAdmin admin)
        {


            var checkAdmin = MyDB.db.Admins.FirstOrDefault(b => b.Email == admin.Email && b.Password==admin.Password);

            if (checkAdmin != null) {

             
                CurrentUser.curUser = checkAdmin;
                return RedirectToAction("Index","Home");
            }
            else
            {

                ModelState.AddModelError("", "The Email or Password is wrong!");
                return View();
            }
           
        }


        [HttpPost]
        public IActionResult Logout()
        {
            CurrentUser.curUser = null;
         
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var Admin = MyDB.db.Admins.FirstOrDefault(a => a.Id == id);

            return View(Admin);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var admin=MyDB.db.Admins.FirstOrDefault(a => a.Id == id);
            return View(admin);
        }
        

        [HttpPost]
        public IActionResult Edit(clsAdmin admin)
        {
            if (CurrentUser.curUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                var nad = MyDB.db.Admins.FirstOrDefault(a => a.Email == admin.Email);
                nad.Name = admin.Name;
                admin.Email = admin.Email;
                admin.Password = admin.Password;

                MyDB.db.SaveChanges();
                return RedirectToAction("Details",admin);
            }
            else
            {
                return View();
            }

            
        }
    }
}
