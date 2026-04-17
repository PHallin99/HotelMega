using HotelMega.Data;
using HotelMega.Models;

namespace HotelMega.Services;

public static class RoomService {
    public static void AddRoom(AppDbContext dbContext, Room room) {
        EntityService<Room>.Add(dbContext, room);
    }

    public static Room GetRoom(AppDbContext dbContext, int roomId) {
        return EntityService<Room>.Get(dbContext, roomId);
    }

    public static ICollection<Room> GetAllRooms(AppDbContext dbContext) {
        return EntityService<Room>.GetAll(dbContext);
    }

    public static void UpdateRoom(AppDbContext dbContext, int roomId, Room newRoom) {
        var selectedRoom = EntityService<Room>.Get(dbContext, roomId);
        selectedRoom.Beds = newRoom.Beds;
        selectedRoom.Booking = newRoom.Booking;
        dbContext.SaveChanges();
    }

    public static void DeleteRoom(AppDbContext dbContext, int roomId) {
        EntityService<Room>.Get(dbContext, roomId).Deleted = true;
        dbContext.SaveChanges();
    }

    public static void DeleteRoom(AppDbContext dbContext, Room room) {
        room.Deleted = true;
        dbContext.SaveChanges();
    }
}