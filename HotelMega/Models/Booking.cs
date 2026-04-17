using System.ComponentModel.DataAnnotations;

namespace HotelMega.Models;

public class Booking(DateTime startDate, DateTime endDate) {
    public int Id { get; init; }
    [Required] public DateTime StartDate { get; set; } = startDate;
    [Required] public DateTime EndDate { get; set; } = endDate;
    [Required] public Customer Customer { get; set; }
    [Required] public Room Room { get; set; }
    [Required] public Invoice Invoice { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public bool Deleted { get; set; }
}