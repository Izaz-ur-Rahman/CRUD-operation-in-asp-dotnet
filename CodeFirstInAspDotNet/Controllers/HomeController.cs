using System.Diagnostics;
using CodeFirstInAspDotNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstInAspDotNet.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentDBContext studentObj;
        private readonly StudentDBContext teacherObj;

        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}
        public HomeController(StudentDBContext StudentObj, StudentDBContext TeacherObj)
        {
            studentObj = StudentObj;
            teacherObj = TeacherObj;
        }
        
      
        public async Task<IActionResult> Index()
        {
            var stdData = await studentObj.Students.ToListAsync();
            return View(stdData);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if(id == null || studentObj.Students == null)
            {
                return NotFound();
            }
            var stdData = await studentObj.Students.FirstOrDefaultAsync(x => x.Id == id);
            if (stdData == null)
            {
                return NotFound();
            }
            return View(stdData);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || studentObj.Students == null)
            {
                return NotFound();
            }
            var stdData = await studentObj.Students.FindAsync(id);
            if(stdData == null)
            {
                return NotFound();
            }
            return View(stdData);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id,Student Std)
        {
            if(id != Std.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                 studentObj.Students.Update(Std);
                await studentObj.SaveChangesAsync();
                return RedirectToAction("Index", "Home");

            }
            return View(Std);
        }

        public IActionResult Create()
        {
            List<SelectListItem> Gender = new()
            {
                new SelectListItem {Value = "Male", Text = "Male"},
                new SelectListItem {Value = "Female", Text = "Female"},
                new SelectListItem {Value = "other", Text = "other"}
            };
            ViewBag.Gender = Gender; 
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student Std)
        {
            if (ModelState.IsValid)
            {
               await studentObj.Students.AddAsync(Std); // for insertion 
               await studentObj.SaveChangesAsync();
                TempData["new_record"] = "Record inserted successfully.";
                return RedirectToAction("Index", "Home");

            }
            return View(Std);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var stdData = await studentObj.Students.FirstOrDefaultAsync(x => x.Id == id);

            return View(stdData);
        }

        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            var stdData = await studentObj.Students.FindAsync(id);
            if(stdData != null)
            {
                studentObj.Students.Remove(stdData);
            }
           await studentObj.SaveChangesAsync();

            return RedirectToAction("Index","Home");
        }

        [Route("Teacher")]
        public IActionResult TeacherView()
        {
            var TData = teacherObj.Teachers.ToList();
            return View(TData);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
