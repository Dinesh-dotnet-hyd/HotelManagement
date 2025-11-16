namespace RoomBooking.Models
{
    public class RoomsAvailableDTO
    {
        public int RoomNumber { get; set; }
        public string Type { get; set; }
        public double Price { get; set; }
        public bool IsAvailable { get; set; }
    }
}
