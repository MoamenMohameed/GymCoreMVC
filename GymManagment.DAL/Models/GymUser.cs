using GymManagmaent.PL.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace GymManagmaent.PL.Models
{
    public class GymUser:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOFBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = default!;

    }

    [Owned] 
    public class Address
    {
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string BuildingNumber { get; set; } = default!;
        
    }
}
