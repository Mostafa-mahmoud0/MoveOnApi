namespace MoveOn.DTOs
{
    public class RegisterDto 
    {
        public string Name { get; set; } 
        public string Email { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public string Goal { get; set; }
        public int AvailableDaysPerWeek { get; set; } 
        public string ChronicDisease { get; set; } 
    
    }
}
