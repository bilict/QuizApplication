using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizApp.Data;
using QuizApp.Models;
using QuizApp.ViewModels;


namespace KvizAplikacija.Controllers
{
    [Authorize]
    public class QuizController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public QuizController(ApplicationDbContext db, UserManager<ApplicationUser> um)
        {
            _db = db;
            _userManager = um;
        }

        // GET: List of available quizzes (samo za ulogirane)
        public async Task<IActionResult> Index()
        {
            var quizzes = await _db.Quizzes.ToListAsync();
            return View(quizzes);
        }

        // GET: Create quiz
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateQuizVm());
        }

        // POST: Create quiz
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateQuizVm vm, string action)
        {
            if (action == "AddQuestion")
            {
                vm.Questions.Add(new CreateQuestionVm());
                return View(vm);
            }

            // Debug: Log the received data
            System.Diagnostics.Debug.WriteLine($"Received vm.Title: {vm.Title}");
            System.Diagnostics.Debug.WriteLine($"Received vm.Questions.Count: {vm.Questions?.Count ?? 0}");
            
            // Fix checkbox binding issue - if checkbox is not checked, it won't be sent
            // So we need to ensure all options have IsCorrect set to false initially
            if (vm.Questions != null)
            {
                for (int i = 0; i < vm.Questions.Count; i++)
                {
                    var question = vm.Questions[i];
                    if (question.Options != null)
                    {
                        for (int j = 0; j < question.Options.Count; j++)
                        {
                            // If the option was not sent in the form (checkbox unchecked), set IsCorrect to false
                            if (Request.Form.ContainsKey($"Questions[{i}].Options[{j}].IsCorrect"))
                            {
                                // Checkbox was checked, value should be "true"
                                question.Options[j].IsCorrect = Request.Form[$"Questions[{i}].Options[{j}].IsCorrect"].ToString() == "true";
                            }
                            else
                            {
                                // Checkbox was not checked, set to false
                                question.Options[j].IsCorrect = false;
                            }
                        }
                    }
                }
            }
            
            for (int i = 0; i < (vm.Questions?.Count ?? 0); i++)
            {
                var question = vm.Questions[i];
                System.Diagnostics.Debug.WriteLine($"Question {i}: Text='{question.Text}'");
                for (int j = 0; j < (question.Options?.Count ?? 0); j++)
                {
                    var option = question.Options[j];
                    System.Diagnostics.Debug.WriteLine($"Question {i}, Option {j}: Text='{option.Text}', IsCorrect={option.IsCorrect}");
                }
            }

            // Basic validation
            if (string.IsNullOrWhiteSpace(vm.Title))
            {
                ModelState.AddModelError("Title", "Naslov kviza je obavezan.");
                System.Diagnostics.Debug.WriteLine("Title is empty");
                return View(vm);
            }

            System.Diagnostics.Debug.WriteLine($"Title: {vm.Title}");

            if (vm.Questions == null || vm.Questions.Count == 0)
            {
                ModelState.AddModelError("Questions", "Kviz mora imati barem jedno pitanje.");
                vm.Questions = new List<CreateQuestionVm> { new CreateQuestionVm() };
                return View(vm);
            }

            // Validate questions and options
            for (int i = 0; i < vm.Questions.Count; i++)
            {
                var question = vm.Questions[i];
                
                if (string.IsNullOrWhiteSpace(question.Text))
                {
                    ModelState.AddModelError($"Questions[{i}].Text", "Pitanje ne može biti prazno.");
                }
                
                if (question.Options == null || question.Options.Count == 0)
                {
                    ModelState.AddModelError($"Questions[{i}].Options", "Pitanje mora imati opcije.");
                    continue;
                }

                bool hasCorrectAnswer = false;
                for (int j = 0; j < question.Options.Count; j++)
                {
                    var option = question.Options[j];
                    if (string.IsNullOrWhiteSpace(option.Text))
                    {
                        ModelState.AddModelError($"Questions[{i}].Options[{j}].Text", "Opcija ne može biti prazna.");
                    }
                    if (option.IsCorrect)
                    {
                        hasCorrectAnswer = true;
                        System.Diagnostics.Debug.WriteLine($"Question {i}, Option {j} is marked as correct");
                    }
                }

                if (!hasCorrectAnswer)
                {
                    ModelState.AddModelError($"Questions[{i}].Options", "Svako pitanje mora imati barem jedan točan odgovor.");
                    System.Diagnostics.Debug.WriteLine($"Question {i} has no correct answer");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            try
            {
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
                await _db.SaveChangesAsync();

                System.Diagnostics.Debug.WriteLine($"Quiz saved successfully with ID: {quiz.Id}");
                return RedirectToAction("Play", new { id = quiz.Id });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving quiz: {ex.Message}");
                ModelState.AddModelError("", "Greška pri spremanju kviza. Pokušajte ponovno.");
                return View(vm);
            }
        }

        // GET: Play quiz (samo za ulogirane)
        public async Task<IActionResult> Play(int id)
        {
            var quiz = await _db.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(qt => qt.Options)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quiz == null) return NotFound();

            var vm = new PlayQuizVm
            {
                QuizId = quiz.Id,
                Title = quiz.Title,
                Questions = quiz.Questions.Select(q => new PlayQuestionVm
                {
                    Id = q.Id,
                    Text = q.Text,
                    Options = q.Options.Select(o => new PlayOptionVm
                    {
                        Id = o.Id,
                        Text = o.Text
                    }).ToList()
                }).ToList()
            };

            return View(vm);
        }

        // POST: Submit quiz answers
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int quizId, Dictionary<string, string> form)
        {
            var quiz = await _db.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(qt => qt.Options)
                .FirstOrDefaultAsync(q => q.Id == quizId);

            if (quiz == null) return NotFound();

            int correct = 0;
            int total = quiz.Questions.Count;

            foreach (var q in quiz.Questions)
            {
                var key = "q_" + q.Id;
                if (form.TryGetValue(key, out var optIdStr) && int.TryParse(optIdStr, out var optId))
                {
                    var chosen = q.Options.FirstOrDefault(o => o.Id == optId);
                    if (chosen != null && chosen.IsCorrect) correct++;
                }
            }

            var user = await _userManager.GetUserAsync(User);

            _db.QuizResults.Add(new QuizResult
            {
                UserId = user!.Id,
                QuizId = quiz.Id,
                Correct = correct,
                Total = total,
                PlayedAt = System.DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            return View("Result", new QuizResultVm
            {
                Quiz = quiz,
                Correct = correct,
                Total = total,
                PlayedAt = System.DateTime.UtcNow
            });
        }

        // GET: User quiz results
        public async Task<IActionResult> MyResults()
        {
            var user = await _userManager.GetUserAsync(User);

            var results = await _db.QuizResults
                .Include(r => r.Quiz)
                .Where(r => r.UserId == user!.Id)
                .OrderByDescending(r => r.PlayedAt)
                .ToListAsync();

            return View(results);
        }
    }
}
