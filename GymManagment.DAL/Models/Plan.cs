using GymManagmaent.PL.Models;

namespace GymCore.Models
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsAvtive { get; set; }
    }
}
