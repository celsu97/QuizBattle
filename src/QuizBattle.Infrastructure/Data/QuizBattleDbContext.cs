using Microsoft.EntityFrameworkCore;
using QuizBattle.Domain;

namespace Quizbattle.Infrastructure.Data
{
    public class QuizBattleDbContext : DbContext
    {
        DbSet<Answer> Answers => Set<Answer>();
        DbSet<Choice> Choices => Set<Choice>();
        DbSet<Question> Questions => Set<Question>();
        DbSet<QuizSession> Sessions => Set<QuizSession>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=quizbattle.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Answer>()
                .HasOne(answer => answer.Question)
                .WithMany(question => question.Answers);
            
            modelBuilder.Entity<Choice>()
                .HasKey(Choice => Choice.Id);
            
            modelBuilder.Entity<Question>()
                .HasMany(Question => Question.Choices);
        }
    }
}