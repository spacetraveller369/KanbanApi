using Microsoft.EntityFrameworkCore;
using KanbanApi.Models;

namespace KanbanApi.Data
{
    public class KanbanDbContext : DbContext
    {
        public KanbanDbContext(DbContextOptions<KanbanDbContext> options) : base(options) { }

        public DbSet<Board> Boards { get; set; }
        public DbSet<List> Lists { get; set; }
        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<List>()
                .HasOne(l => l.Board)
                .WithMany(b => b.Lists)
                .HasForeignKey(l => l.BoardId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Card>()
                .HasOne(c => c.List)
                .WithMany(l => l.Cards)
                .HasForeignKey(c => c.ListId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<Board>().HasData(
                new Board { Id = 1, Title = "Main Project Board", Description = "Work tasks management" }
            );

            modelBuilder.Entity<List>().HasData(
                new List { Id = 1, BoardId = 1, Title = "To Do", Position = 1 },
                new List { Id = 2, BoardId = 1, Title = "In Progress", Position = 2 }
            );

            modelBuilder.Entity<Card>().HasData(
                new Card { Id = 1, ListId = 1, Title = "Setup Docker", Description = "Configure compose environment", Position = 1 },
                new Card { Id = 2, ListId = 2, Title = "Write Code", Description = "Implement Web API with Redis", Position = 1 }
            );
        }
    }
}