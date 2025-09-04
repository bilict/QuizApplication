using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuizApp.Models
{
    public class QuizResult
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public int QuizId { get; set; }
        [ForeignKey(nameof(QuizId))]
        public Quiz? Quiz { get; set; }

        public int Correct { get; set; }
        public int Total { get; set; }
        public DateTime PlayedAt { get; set; } = DateTime.UtcNow;
    }
}