using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Data;
using QuizApp.Models;
using QuizApp.ViewModels;
using System.Linq;

namespace KvizAplikacija.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            if (!User.IsInRole("Admin") && !User.Claims.Any(c => c.Type == "IsAdmin" && c.Value == "True"))
                return Forbid();

            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!User.IsInRole("Admin") && !User.Claims.Any(c => c.Type == "IsAdmin" && c.Value == "True"))
                return Forbid();

            var model = new CreateQuizVm(); // must have ()
            return View(model); // Automatically searches /Views/Admin/Create.cshtml
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateQuizVm vm)
        {
            if (!User.IsInRole("Admin") && !User.Claims.Any(c => c.Type == "IsAdmin" && c.Value == "True"))
                return Forbid();

            if (!ModelState.IsValid)
                return View(vm);

            var quiz = new Quiz
            {
                Title = vm.Title,
                Questions = vm.Questions.Select(q => new Question
                {
                    Text = q.Text,
                    Options = q.Options.Select(o => new Option
                    {
                        Text = o.Text,
                        IsCorrect = o.IsCorrect
                    }).ToList()
                }).ToList()
            };

            _db.Quizzes.Add(quiz);
            _db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}