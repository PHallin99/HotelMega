using HotelMega.Core;
using HotelMega.Data;
using HotelMega.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelMega.Services;

public static class BookingService {
    public static ICollection<Booking> GetAllBookings(AppDbContext dbContext) {
        return EntityService<Booking>.GetAll(dbContext);
    }

    public static void CreateBooking(AppDbContext dbContext, Room room, Customer customer, DateTime startDate, DateTime endDate, int totalGuests) {
        var booking = new Booking(startDate, endDate) {
                Room = room,
                Customer = customer,
        };

        var bookingDaySpan = booking.EndDate - booking.StartDate;
        booking.Invoice = new Invoice(Convert.ToDecimal(ProgramConstants.PricePerBedPerNight * bookingDaySpan.Days * totalGuests));
        EntityService<Booking>.Add(dbContext, booking);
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

    public static List<Room> GetAvailableRooms(AppDbContext dbContext, DateTime startDate, DateTime endDate, int totalGuests) {
        var bookedRoomIds = dbContext.Bookings
                .Include(b => b.Invoice)
                .Where(b => b.StartDate <= endDate && b.EndDate >= startDate && !b.Invoice.Deleted && !b.Deleted)
                .Select(b => b.Room.Id)
                .ToHashSet();

        var availableRooms = dbContext.Rooms
                .Where(r => !r.Deleted && !bookedRoomIds.Contains(r.Id))
                .ToList()
                .Where(r => CanAccommodateGuests(r, totalGuests))
                .ToList();

        return availableRooms;
    }

    private static bool CanAccommodateGuests(Room room, int guestCount) {
        int maxBeds;
        switch (room.RoomType) {
            case RoomType.Single:
                maxBeds = 2;
                break;
            case RoomType.Double:
                maxBeds = 4;
                break;
            default:
                maxBeds = 0;
                break;
        }

        return guestCount <= maxBeds;
    }

    public static int CancelExpiredBooking(AppDbContext dbContext) {
        var expiredBookings = dbContext.Bookings
                .Include(b => b.Invoice)
                .Where(b => !b.Invoice.IsPaid && b.Invoice.PayDeadline < DateTime.Now && !b.Deleted)
                .ToList();

        foreach (var booking in expiredBookings) {
            booking.Deleted = true;
        }

        dbContext.Bookings.RemoveRange(expiredBookings);
        dbContext.SaveChanges();
        return expiredBookings.Count;
    }
}