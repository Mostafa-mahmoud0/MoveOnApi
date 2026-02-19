
namespace MoveOn.Models
{
    public class WorkoutDayExercise
    {
        public int WorkoutDayId { get; set; }
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public int DurationMinutes { get; set; }

        public WorkoutDay WorkoutDay { get; set; }
        public Exercise Exercise { get; set; }
    }
}