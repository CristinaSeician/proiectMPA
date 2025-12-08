namespace proiectMPA.Models
{
    public class BeautyHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        public int StylistId { get; set; }
        public Stylist? Stylist { get; set; }

        // Input pentru ML
        public string Season { get; set; }
        public string Budget { get; set; }
        public string Lifestyle { get; set; }
        public string NailCondition { get; set; }
        public string PreviousStyle { get; set; }

        // Predicții ML
        public string? PredictedShape { get; set; }
        public string? PredictedColor { get; set; }
        public int? PredictedDuration { get; set; } // minute
    }
}
