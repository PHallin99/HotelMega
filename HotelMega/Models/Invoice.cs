namespace HotelMega.Models;

public class Invoice (decimal price) {
    public int Id { get; init; }
    public decimal Price { get; init; } = price;
    public DateTime PayDeadline { get; init; } = DateTime.Now.AddDays(10);
    public bool IsPaid { get; set; }
    public bool Deleted { get; set; }
}