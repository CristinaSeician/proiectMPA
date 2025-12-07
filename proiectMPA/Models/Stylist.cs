namespace proiectMPA.Models
{
    public class Stylist
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ExperienceLevel { get; set; }

        public ICollection<BeautyHistory> BeautyHistories { get; set; }
    }
}
