using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuizApp.ViewModels
{
    public class CreateQuizVm
    {
        [Required(ErrorMessage = "Naslov kviza je obavezan")]
        public string Title { get; set; } = string.Empty;

        public List<CreateQuestionVm> Questions { get; set; } = new List<CreateQuestionVm>
        {
            new CreateQuestionVm()
        };

        // Polje za razlikovanje akcija (spremanje ili dodavanje pitanja)
        public string? Action { get; set; }
    }

    public class CreateQuestionVm
    {
        [Required(ErrorMessage = "Pitanje je obavezno")]
        public string Text { get; set; } = string.Empty;

        public List<CreateOptionVm> Options { get; set; } = new List<CreateOptionVm>
        {
            new CreateOptionVm(),
            new CreateOptionVm(),
            new CreateOptionVm(),
            new CreateOptionVm()
        };

        public bool HasCorrectAnswer => Options?.Any(o => o.IsCorrect) ?? false;

        public CreateQuestionVm()
        {
            // Ensure options are initialized
            Options = new List<CreateOptionVm>
            {
                new CreateOptionVm(),
                new CreateOptionVm(),
                new CreateOptionVm(),
                new CreateOptionVm()
            };
        }
    }

    public class CreateOptionVm
    {
        [Required(ErrorMessage = "Opcija je obavezna")]
        public string Text { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }
    }
}