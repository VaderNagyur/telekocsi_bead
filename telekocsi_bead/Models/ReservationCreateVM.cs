using System.ComponentModel.DataAnnotations;

namespace telekocsi_bead.Models
{
    public class ReservationCreateVM
    {
        public int RideId { get; set; }

        public string RouteText { get; set; } = "";
        public DateTime DepartureTime { get; set; }
        public int FreeSeats { get; set; }
        public int Price { get; set; }
        public int PricePerKm { get; set; }

        [Required(ErrorMessage = "Név kötelező.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Email kötelező.")]
        [EmailAddress(ErrorMessage = "Hibás email formátum.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Telefonszám kötelező.")]
        public string Phone { get; set; } = "";

        [Range(1, 20, ErrorMessage = "A helyek száma 1 és 20 között lehet.")]
        public int Seats { get; set; } = 1;
    }
}
