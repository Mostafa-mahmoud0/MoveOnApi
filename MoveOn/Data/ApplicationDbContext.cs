
namespace MoveOn.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<BodyProfile> BodyProfiles { get; set; }
        public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
        public DbSet<WorkoutDay> WorkoutDays { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<WorkoutDayExercise> WorkoutDayExercises { get; set; }
        public DbSet<MealPlan> MealPlans { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<MealFood> MealFoods { get; set; }
        public DbSet<FoodScan> FoodScans { get; set; }
        public DbSet<ChatRequest> ChatRequests { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Message> Messages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===================== Composite Keys =====================
            modelBuilder.Entity<WorkoutDayExercise>()
                .HasKey(wde => new { wde.WorkoutDayId, wde.ExerciseId });

            modelBuilder.Entity<MealFood>()
                .HasKey(mf => new { mf.MealId, mf.FoodId });

            // ===================== User Relations =====================

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.BodyProfile)
                .WithOne(bp => bp.User)
                .HasForeignKey<BodyProfile>(bp => bp.UserId);

            modelBuilder.Entity<WorkoutPlan>()
                .HasOne(wp => wp.User)
                .WithMany(u => u.WorkoutPlans)
                .HasForeignKey(wp => wp.UserId);

            modelBuilder.Entity<MealPlan>()
                .HasOne(mp => mp.User)
                .WithMany(u => u.MealPlans)
                .HasForeignKey(mp => mp.UserId);

            modelBuilder.Entity<FoodScan>()
                .HasOne(fs => fs.User)
                .WithMany(u => u.FoodScans)
                .HasForeignKey(fs => fs.UserId);

            // ===================== Workout Relations =====================

            modelBuilder.Entity<WorkoutDay>()
                .HasOne(wd => wd.WorkoutPlan)
                .WithMany(wp => wp.WorkoutDays)
                .HasForeignKey(wd => wd.WorkoutPlanId);

            modelBuilder.Entity<WorkoutDayExercise>()
                .HasOne(wde => wde.WorkoutDay)
                .WithMany(wd => wd.WorkoutDayExercises)
                .HasForeignKey(wde => wde.WorkoutDayId);

            modelBuilder.Entity<WorkoutDayExercise>()
                .HasOne(wde => wde.Exercise)
                .WithMany(e => e.WorkoutDayExercises)
                .HasForeignKey(wde => wde.ExerciseId);

            // ===================== Meal Relations =====================

            modelBuilder.Entity<Meal>()
                .HasOne(m => m.MealPlan)
                .WithMany(mp => mp.Meals)
                .HasForeignKey(m => m.MealPlanId);

            modelBuilder.Entity<MealFood>()
                .HasOne(mf => mf.Meal)
                .WithMany(m => m.MealFoods)
                .HasForeignKey(mf => mf.MealId);

            modelBuilder.Entity<MealFood>()
                .HasOne(mf => mf.Food)
                .WithMany(f => f.MealFoods)
                .HasForeignKey(mf => mf.FoodId);

            // ===================== Chat Relations (FIXED) =====================

            // Fix ChatRequest: Multiple cascade paths to User
            modelBuilder.Entity<ChatRequest>(entity =>
            {
                entity.HasOne(cr => cr.Sender)
                    .WithMany()
                    .HasForeignKey(cr => cr.SenderId)
                    .OnDelete(DeleteBehavior.Restrict); // Prevent Cycle

                entity.HasOne(cr => cr.Receiver)
                    .WithMany()
                    .HasForeignKey(cr => cr.ReceiverId)
                    .OnDelete(DeleteBehavior.NoAction); // Prevent Cycle
            });

            // Fix Chat: Multiple paths to User
            modelBuilder.Entity<Chat>(entity =>
            {
                entity.HasOne(c => c.User1)
                    .WithMany()
                    .HasForeignKey(c => c.User1Id)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.User2)
                    .WithMany()
                    .HasForeignKey(c => c.User2Id)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.ChatRequest)
                    .WithOne(cr => cr.Chat)
                    .HasForeignKey<Chat>(c => c.ChatRequestId);
            });

            // Fix Messages: Prevent cascade on Sender delete
            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasOne(m => m.Chat)
                    .WithMany(c => c.Messages)
                    .HasForeignKey(m => m.ChatId)
                    .OnDelete(DeleteBehavior.Cascade); // Keeping cascade for the Chat itself

                entity.HasOne(m => m.Sender)
                    .WithMany()
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
