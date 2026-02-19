namespace MoveOn.Models
{
    public class BodyProfile
    {
        [Key]
        public int BodyProfileId { get; set; }
        public string UserId { get; set; }
        public float Bmr { get; set; }
        public float Bmi { get; set; }
        public float BodyFatPercentage { get; set; }
        public float MuscleMass { get; set; }
        public DateTime CalculatedAt { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

    }
}