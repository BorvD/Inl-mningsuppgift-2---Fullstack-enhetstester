using Microsoft.EntityFrameworkCore;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Enums;

namespace MonsterBattleGame.Infrastructure.Data
{
    // ApplicationDbContext kopplar C#-koden till databasen (EF Core)
    public class ApplicationDbContext : DbContext
    {
        // Konstruktor där DbContextOptions injiceras via Dependency Injection
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        // TABELLER I DATABASEN

        public DbSet<Monster> Monsters { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Battle> Battles { get; set; }


        // KONFIGURATION AV MODELLER OCH RELATIONER

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Viktigt: kör base först
            base.OnModelCreating(modelBuilder);


            // Seed data (startdata i databasen)

            modelBuilder.Entity<Monster>().HasData(
                new Monster
                {
                    Id = 1,
                    Name = "Fire Dragon",
                    Type = MonsterType.Fire,
                    MaxHealth = 100,
                    CurrentHealth = 100,
                    AttackPower = 25
                },
                new Monster
                {
                    Id = 2,
                    Name = "Water Serpent",
                    Type = MonsterType.Water,
                    MaxHealth = 100,
                    CurrentHealth = 100,
                    AttackPower = 20
                },
                new Monster
                {
                    Id = 3,
                    Name = "Grass Golem",
                    Type = MonsterType.Grass,
                    MaxHealth = 100,
                    CurrentHealth = 100,
                    AttackPower = 22
                }
            );


            // En User kan ha många Battles
            // En Battle tillhör en User (Foreign Key: UserId)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Battles)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId);
        }
    }
}