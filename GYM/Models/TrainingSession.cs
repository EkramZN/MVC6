namespace GYM.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public DateTime SessionDateTime { get; set; }
    }
}
