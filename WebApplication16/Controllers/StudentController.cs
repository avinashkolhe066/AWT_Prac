using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication16.Models;

namespace WebApplication16.Controllers
{
    public class StudentController : Controller
    {
        Student stud=new Student();
        // GET: Student
        public ActionResult Index()
        {
            stud.Id = 1;
            stud.Name = "Test";
            stud.Percentage = 90;
            return View(stud);
        }
    }
}