namespace proiectMPA.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal BasePrice { get; set; }

        public ICollection<BeautyHistory> BeautyHistories { get; set; }
    }
}
