namespace RoomBooking.Models
{
    public class RoomBookingModel
    {
        public int Id {  get; set; }
        public int RoomNumber {  get; set; }    
        public string CustomerName {  get; set; }
        public string CustomerEmail {  get; set; }
        public DateOnly CheckInDate {  get; set; }
        public DateOnly CheckOutDate { get; set; }
        public double Price {  get; set; }

    }
}
