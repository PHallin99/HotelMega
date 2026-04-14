using System.ComponentModel.DataAnnotations;

namespace HotelMega.Models {
    public class Room {
        public int Id { get; init; }
        [Required] public int Beds { get; set; }
        public Booking Booking { get; set; }
    }
}