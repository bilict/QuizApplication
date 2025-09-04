using QuizApp.Models;

namespace QuizApp.ViewModels
{
    public class QuizResultVm
    {
        public Quiz Quiz { get; set; } = null!;
        public int Correct { get; set; }
        public int Total { get; set; }
        public DateTime PlayedAt { get; set; }

        // Izračun postotka 
        public double Percentage => Total == 0 ? 0 : (double)Correct / Total * 100;
    }
}