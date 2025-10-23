using Microsoft.EntityFrameworkCore;
namespace FeedbackApp.Models
{
    public class ApplicationContext:DbContext
    {
        public DbSet<Feedback> Feedbacks { get; set; }
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { 
            Database.EnsureCreated();
        }
    }
}
