
namespace MoveOn.Models
{
    public class WorkoutDay
    {
        [Key]
        public int WorkoutDayId { get; set; }
        public int WorkoutPlanId { get; set; }
        public int DayNumber { get; set; }
        public string FocusArea { get; set; }
        public WorkoutPlan WorkoutPlan { get; set; } // ✅


        public ICollection<WorkoutDayExercise> WorkoutDayExercises { get; set; }
    }
}