using HotelMega.Data;
using HotelMega.Models;

namespace HotelMega.Services;

public static class BookingService {
    public static ICollection<Booking> GetAllBookings(AppDbContext dbContext) {
        return EntityService<Booking>.GetAll(dbContext);
    }

    public static void CreateBooking(AppDbContext dbContext, Room room, Customer customer, DateTime startDate, DateTime endDate) {
        EntityService<Booking>.Add(dbContext, new Booking(startDate, endDate) {
            Room = room,
            Customer = customer
        });
    }

    public static void CheckIn(AppDbContext dbContext, int bookingId) {
        var booking = EntityService<Booking>.Get(dbContext, bookingId);
        booking.CheckInDate = DateTime.Now;
        dbContext.SaveChanges();
    }

    public static void CheckOut(AppDbContext dbContext, int bookingId) {
        var booking = EntityService<Booking>.Get(dbContext, bookingId);
        booking.CheckOutDate = DateTime.Now;
        dbContext.SaveChanges();
    }

    public static List<Room> GetAvailableRooms(AppDbContext dbContext, DateTime startDate, DateTime endDate) {
        var bookedRoomIds = dbContext.Bookings
            .Where(b => b.StartDate <= endDate && b.EndDate >= startDate)
            .Select(b => b.Room.Id)
            .ToHashSet();

        var availableRooms = dbContext.Rooms
            .Where(r => !r.Deleted && !bookedRoomIds.Contains(r.Id))
            .ToList();

        return availableRooms;
    }
}