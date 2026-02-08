using Microsoft.AspNetCore.Identity;
using System;

namespace telekocsi_bead.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int RideId { get; set; }
        public Ride? Ride { get; set; }

        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string UserId { get; set; } = "";
        public IdentityUser? User { get; set; }
        public int Seats { get; set; } = 1;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
