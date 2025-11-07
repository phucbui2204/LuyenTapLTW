using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LuyenTapLTW.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LuyenTapLTW.Controllers
{
    public class StudentController : Controller
    {
        // Dữ liệu tạm dùng static list (demo)
        private static List<Student> _listStudents = new List<Student>()
        {
            new Student { Id = 101, Name = "Hải Nam", Branch = Branch.IT, Gender = Gender.Male, IsRegular = true, DateOfBirth = new DateTime(2001,1,1), Address = "A1-2018", Email = "nam@g.com" },
            new Student { Id = 102, Name = "Minh Tú", Branch = Branch.BE, Gender = Gender.Female, IsRegular = true, DateOfBirth = new DateTime(2001,1,1), Address = "A2-2018", Email = "tu@g.com" },
            new Student { Id = 103, Name = "Hoàng Phong", Branch = Branch.CE, Gender = Gender.Male, IsRegular = false, DateOfBirth = new DateTime(2001,1,1), Address = "A3-2019", Email = "phong@g.com" },
            new Student { Id = 104, Name = "Xuân Mai", Branch = Branch.EE, Gender = Gender.Female, IsRegular = false, DateOfBirth = new DateTime(2001,1,1), Address = "A4-2021", Email = "mai@g.com" }
        };

        [HttpGet]
        public IActionResult Index()
        {
            return View(_listStudents);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.AllBranches = Enum.GetValues(typeof(Branch))
                                       .Cast<Branch>()
                                       .Select(b => new SelectListItem { Text = b.ToString(), Value = ((int)b).ToString() })
                                       .ToList();

            ViewBag.AllGenders = Enum.GetValues(typeof(Gender))
                                     .Cast<Gender>()
                                     .Select(g => new SelectListItem { Text = g.ToString(), Value = ((int)g).ToString() })
                                     .ToList();

            return View(new Student { DateOfBirth = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                // refill viewbag nếu model invalid
                ViewBag.AllBranches = Enum.GetValues(typeof(Branch))
                                       .Cast<Branch>()
                                       .Select(b => new SelectListItem { Text = b.ToString(), Value = ((int)b).ToString() })
                                       .ToList();

                ViewBag.AllGenders = Enum.GetValues(typeof(Gender))
                                         .Cast<Gender>()
                                         .Select(g => new SelectListItem { Text = g.ToString(), Value = ((int)g).ToString() })
                                         .ToList();

                return View(student);
            }

            student.Id = (_listStudents.Any() ? _listStudents.Max(s => s.Id) : 100) + 1;
            _listStudents.Add(student);
            return RedirectToAction(nameof(Index));
        }
    }
}
