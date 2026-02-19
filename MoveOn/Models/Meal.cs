
namespace MoveOn.Models
{
    public class Meal
    {
        [Key]
        public int MealId { get; set; }
        public int MealPlanId { get; set; }
        public string MealType { get; set; }
        public int TotalCalories { get; set; }
        [ForeignKey("MealPlanId")]
        public MealPlan MealPlan { get; set; }

        public ICollection<MealFood> MealFoods { get; set; }
    }
}