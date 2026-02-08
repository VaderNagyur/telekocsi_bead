using System;
using System.Collections.Generic;

namespace telekocsi_bead.Models
{
    public class Ride
    {
        public int Id { get; set; }

        public int FromLocationId { get; set; }
        public Location? FromLocation { get; set; }

        public int ToLocationId { get; set; }
        public Location? ToLocation { get; set; }

        public DateTime DepartureTime { get; set; }

        public int DistanceKm { get; set; }

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public List<Reservation> Reservations { get; set; } = new();
    }
}
