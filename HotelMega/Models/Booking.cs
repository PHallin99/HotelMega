using System.ComponentModel.DataAnnotations;

namespace HotelMega.Models;

public class Booking(DateTime startDate, DateTime endDate)  {
    public int Id { get; init; }
    [Required] public DateTime StartDate { get; set; } = startDate;
    [Required] public DateTime EndDate { get; set; } = endDate;
    public Customer Customer { get; set; }
    public Room Room { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public bool IsPaid { get; set; }
    
    
}