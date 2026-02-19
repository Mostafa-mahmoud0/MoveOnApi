

namespace MoveOn.Models
{
    public class User : IdentityUser
    {
        [Required]
        public string Name { get; set; }

        public string Gender { get; set; }
        public int Age { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public string Goal { get; set; }
        public int AvailableDaysPerWeek { get; set; }
        public string ChronicDisease { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relationships
        public BodyProfile BodyProfile { get; set; }
        public ICollection<WorkoutPlan> WorkoutPlans { get; set; }
        public ICollection<MealPlan> MealPlans { get; set; }
        public ICollection<FoodScan> FoodScans { get; set; }
    }
}
