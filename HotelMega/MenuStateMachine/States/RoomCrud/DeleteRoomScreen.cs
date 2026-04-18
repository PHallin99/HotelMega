using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class DeleteRoomScreen(Context context) : MenuScreen("Delete Room", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        StateSelection = StateTransitions[0];
        using var dbContext = AppDbContextFactory.GetDbContext();
        var rooms = dbContext.Rooms.Where(r => !r.Deleted).ToList();
        if (rooms.Count <= 0) {
            WriteNotFoundMarkup("room");
            PauseForInput();
            base.RunState();
        }

        var selectedRoom = AnsiConsole.Prompt(new SelectionPrompt<Room>()
                .Title("Select Room")
                .AddChoices(rooms)
                .UseConverter(r => $"[cyan]Room {r.Id}[/] - {r.Beds} beds - {(r.IsOutOfOrder ? "[red]Out of Order[/]" : "[green]Available[/]")}"));

        if (dbContext.Bookings.Include(b => b.Room).Any(b => b.Room.Id == selectedRoom.Id)) {
            AnsiConsole.MarkupLineInterpolated($"[red]Room {selectedRoom.Id} has active bookings! Can't delete this room![/]");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
        }

        RoomService.DeleteRoom(dbContext, selectedRoom.Id);
        UiHelpers.WriteRoomTable(selectedRoom);
        AnsiConsole.MarkupLine($"Room {selectedRoom.Id} was marked as deleted!");
        PauseForInput();
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}