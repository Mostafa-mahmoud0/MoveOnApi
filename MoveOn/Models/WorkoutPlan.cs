
namespace MoveOn.Models
{
    public class WorkoutPlan
    {
        [Key]
        public int WorkoutPlanId { get; set; }
        public string UserId { get; set; }
        public string Goal { get; set; }
        public int TotalDays { get; set; }
        public DateTime CreatedAt { get; set; }

        // أضف هذا السطر لإصلاح الخطأ
        [ForeignKey("UserId")]
        public User User { get; set; }

        public ICollection<WorkoutDay> WorkoutDays { get; set; }
    }
}