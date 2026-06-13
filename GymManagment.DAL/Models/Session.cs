namespace GymManagmaent.PL.Models
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = default;
        public int Capcity { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
