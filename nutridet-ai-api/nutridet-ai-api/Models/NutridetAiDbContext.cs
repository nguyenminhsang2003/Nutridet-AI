using Microsoft.EntityFrameworkCore;
using System;

namespace nutridet_ai_api.Models
{
    public class NutridetAiDbContext : DbContext
    {
        public NutridetAiDbContext(DbContextOptions<NutridetAiDbContext> options)
        : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<ScanImage> ScanImages { get; set; }
        public DbSet<OutputNutrition> OutputNutritions { get; set; }
        public DbSet<NutritionVisualRule> NutritionVisualRules { get; set; }
        public DbSet<OutputNutritionVisual> OutputNutritionVisuals { get; set; }
        public DbSet<NutritionExcerciseRule> NutritionExcerciseRules { get; set; }
        public DbSet<OutputNutritionExcercise> OutputNutritionExcercises { get; set; }
        public DbSet<DebtResult> DebtResults { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ScanImage>()
                .HasOne(x => x.User)
                .WithMany(u => u.ScanImages)
                .HasForeignKey(x => x.UserId);

            modelBuilder.Entity<ScanImage>()
                .HasIndex(x => new { x.UserId, x.CreatedAt });

            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique()
                .HasFilter("\"Email\" IS NOT NULL");

            modelBuilder.Entity<OutputNutrition>()
                .HasOne(x => x.ScanImage)
                .WithOne(s => s.OutputNutrition)
                .HasForeignKey<OutputNutrition>(o => o.ScanImageId)
                .IsRequired();

            // ScanImage.OutputNutrition is optional during processing/confirmation.
            modelBuilder.Entity<ScanImage>()
                .Navigation(s => s.OutputNutrition)
                .IsRequired(false);


            modelBuilder.Entity<OutputNutritionVisual>()
                .HasOne(x => x.OutputNutrition)
                .WithMany(u => u.OutputNutritionVisuals)
                .HasForeignKey(x => x.OutputNutritionId);

            modelBuilder.Entity<OutputNutritionExcercise>()
                .HasOne(x => x.OutputNutrition)
                .WithMany(u => u.OutputNutritionExcercises)
                .HasForeignKey(x => x.OutputNutritionId);

            modelBuilder.Entity<DebtResult>()
                .HasOne(x => x.OutputNutrition)
                .WithOne(x => x.DebtResult)
                .HasForeignKey<DebtResult>(x => x.OutputNutritionId);

            modelBuilder.Entity<DebtResult>()
                .HasIndex(x => x.OutputNutritionId)
                .IsUnique();

            modelBuilder.Entity<DebtResult>()
                .HasIndex(x => x.RuleVersion);

            modelBuilder.Entity<NutritionVisualRule>()
                .ToTable(table => table.HasCheckConstraint(
                    "CK_NutritionVisualRules_ReferenceAmount_Positive",
                    "\"ReferenceAmount\" > 0"));

            modelBuilder.Entity<NutritionExcerciseRule>()
                .ToTable(table => table.HasCheckConstraint(
                    "CK_NutritionExcerciseRules_ReferenceAmount_Positive",
                    "\"ReferenceAmount\" > 0"));

            // Seed dữ liệu rule mặc định (thay cho migration SeedNutritionRules viết tay).
            // CreatedAt dùng giá trị cố định vì HasData không nhận giá trị động.
            var seedDate = new DateTime(2026, 12, 29, 0, 0, 0, DateTimeKind.Unspecified);

            modelBuilder.Entity<NutritionVisualRule>().HasData(
                new NutritionVisualRule { Id = 1, Nutrient = "energyKcal", ReferenceAmount = 100m, VisualName = "kcal", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 2, Nutrient = "carbohydrateG", ReferenceAmount = 10m, VisualName = "g carbohydrate", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 3, Nutrient = "sugarG", ReferenceAmount = 4m, VisualName = "cục đường", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 4, Nutrient = "proteinG", ReferenceAmount = 10m, VisualName = "g protein", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 5, Nutrient = "fatG", ReferenceAmount = 10m, VisualName = "g chất béo", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 6, Nutrient = "saturatedFatG", ReferenceAmount = 5m, VisualName = "g chất béo bão hòa", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 7, Nutrient = "fiberG", ReferenceAmount = 5m, VisualName = "g chất xơ", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 8, Nutrient = "sodiumMg", ReferenceAmount = 500m, VisualName = "mg natri", CreatedAt = seedDate },
                new NutritionVisualRule { Id = 9, Nutrient = "cholesterolMg", ReferenceAmount = 100m, VisualName = "mg cholesterol", CreatedAt = seedDate }
            );

            modelBuilder.Entity<NutritionExcerciseRule>().HasData(
                new NutritionExcerciseRule { Id = 1, Nutrient = "energyKcal", ReferenceAmount = 5m, Excercise = "Đi bộ nhẹ (ước tính)", Unit = "phút", CreatedAt = seedDate },
                new NutritionExcerciseRule { Id = 2, Nutrient = "sugarG", ReferenceAmount = 25m, Excercise = "Vận động (ước tính)", Unit = "phút", CreatedAt = seedDate }
            );
        }
    }
}
