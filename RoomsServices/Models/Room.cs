using System.ComponentModel.DataAnnotations;

namespace RoomsServices.Models
{
    public class Room
    {
        [Key]
        public int RoomNumber {  get; set; }
        public string Type {  get; set; }
        public double Price { get; set; }
        public bool IsAvailable {  get; set; }
    }
}

