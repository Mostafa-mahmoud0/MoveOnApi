
namespace MoveOn.Models
{
    public class MealPlan
    {
        [Key]
        public int MealPlanId { get; set; }
        public string UserId { get; set; }
        public string Goal { get; set; }
        public int DailyCalories { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Meal> Meals { get; set; }
        public User User { get; set; }   // ✅

    }
}