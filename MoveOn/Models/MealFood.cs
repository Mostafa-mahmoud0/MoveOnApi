
namespace MoveOn.Models
{
    public class MealFood
    {
        public int MealId { get; set; }
        public int FoodId { get; set; }
        public float Quantity { get; set; }

        public Meal Meal { get; set; }
        public Food Food { get; set; }
    }
}