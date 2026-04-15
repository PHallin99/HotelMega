using System.ComponentModel.DataAnnotations;

namespace HotelMega.Models;

public class Room(int beds) {
    public int Id { get; init; }
    [Required] public RoomType RoomType { get; set; }
    [Required] public int Beds { get; set; } = beds;
    public ICollection<Booking> Booking { get; set; }
    public bool IsBooked { get; set; }
    public bool IsOutOfOrder { get; set; }
    public bool Deleted { get; set; }
}

public enum RoomType {
    Single,
    Double
}