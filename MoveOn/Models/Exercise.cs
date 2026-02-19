
namespace MoveOn.Models
{
    public class Exercise
    {
        [Key]
        public int ExerciseId { get; set; }
        public string Name { get; set; }
        public string MuscleGroup { get; set; }
        public string Equipment { get; set; }
        public float CaloriesBurnedPerMin { get; set; }
        public ICollection<WorkoutDayExercise> WorkoutDayExercises { get; set; }

    }
}