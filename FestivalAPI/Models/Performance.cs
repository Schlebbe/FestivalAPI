namespace FestivalAPI.Models
{
    public class Performance
    {
        public int Id { get; set; }
        public Artist Artist { get; set; }
        public Stage Stage { get; set; }
        public DateTime Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
