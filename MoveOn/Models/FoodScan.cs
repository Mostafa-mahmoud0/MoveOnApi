
namespace MoveOn.Models
{
    public class FoodScan
    {
        [Key]
        public int FoodScanId { get; set; }
        public string UserId { get; set; }
        public string ImagePath { get; set; }
        public string DetectedFood { get; set; }
        public int EstimatedCalories { get; set; }
        public DateTime ScanDate { get; set; }
        public User User { get; set; }   // ✅

    }
}