namespace telekocsi_bead.Models
{
    public class Car
    {
        public int Id { get; set; }

        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string PlateNumber { get; set; } = "";

        public int SeatsTotal { get; set; }
    }
}
