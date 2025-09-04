using System.Collections.Generic;

namespace QuizApp.ViewModels
{
    public class PlayQuizVm
    {
        public int QuizId { get; set; }
        public string Title { get; set; }
        public List<PlayQuestionVm> Questions { get; set; } = new();
    }

    public class PlayQuestionVm
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public List<PlayOptionVm> Options { get; set; } = new();
    }

    public class PlayOptionVm
    {
        public int Id { get; set; }
        public string Text { get; set; }
    }
}