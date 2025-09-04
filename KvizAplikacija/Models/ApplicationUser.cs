using Microsoft.AspNetCore.Identity;
using System;

namespace QuizApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsAdmin { get; set; } = false;
        public string DisplayName { get; set; } = string.Empty;
        public DateTime DateRegistered { get; set; } = DateTime.UtcNow;
    }
}