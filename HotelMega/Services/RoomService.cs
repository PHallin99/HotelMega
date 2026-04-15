using HotelMega.Data;
using HotelMega.Models;

namespace HotelMega.Services;

public static class RoomService {
    public static void AddRoom(AppDbContext dbContext, Room room) {
        dbContext.Rooms.Add(room);
        dbContext.SaveChanges();
    }

    public static Room GetRoom(AppDbContext dbContext, int roomId) {
        return dbContext.Rooms.First(r => r.Id == roomId);
    }

    public static ICollection<Room> GetAllRooms(AppDbContext dbContext) {
        return dbContext.Rooms.ToList();
    }

    public static void UpdateRoom(AppDbContext dbContext, int targetId, Room newRoom) {
        var selectedRoom = dbContext.Rooms.First(r => r.Id == targetId);
        selectedRoom.Beds = newRoom.Beds;
        selectedRoom.IsBooked = newRoom.IsBooked;
        selectedRoom.Booking = newRoom.Booking;
        dbContext.SaveChanges();
    }

    public static void DeleteRoom(AppDbContext dbContext, int roomId) {
        dbContext.Rooms.First(r => r.Id == roomId).IsBooked = true;
        dbContext.SaveChanges();
    }
}