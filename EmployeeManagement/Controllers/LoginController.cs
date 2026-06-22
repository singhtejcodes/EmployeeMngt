using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagement.Models;

namespace EmployeeManagement.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public List<Login> PutValue()
        {
            var users = new List<Login>
            {
                new Login{id=1,username="admin",password="zyx123"},
                new Login{id=2,username="mycodingproject",password="myc546"},

            };

            return users;
        }

        [HttpPost]
        public IActionResult Verify(Login usr)
        {
            var u = PutValue();

            var ue = u.Where(u => u.username.Equals(usr.username));
            var up = ue.Where(p => p.password.Equals(usr.password));

            if (up.Count() == 1)
            {
                ViewBag.message = "Login Success";
                // Redirect to EmployeeController Index action
                return RedirectToAction("Index", "Employee");
            }
            else
            {
                ViewBag.message = "Login Failed";
                return View("Index");
            }
        }

    }
}
