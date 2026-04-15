using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class DeleteRoomScreen(Context context) : MenuScreen("Delete Room", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        var appDbContext = AppDbContextFactory.GetDbContext();
        var rooms = appDbContext.Rooms.ToList();
        var selectedRoom = AnsiConsole.Prompt(new SelectionPrompt<Room>()
            .Title("Select Room")
            .AddChoices(rooms)
            .UseConverter(r => $"[cyan]Room {r.Id}[/] - {r.Beds} beds - {(r.IsOutOfOrder ? "[red]Out of Order[/]" : "[green]Available[/]")}"));

        selectedRoom.Deleted = true;
        AnsiConsole.MarkupLine($"Room {selectedRoom.Id} was marked as deleted!");
        appDbContext.SaveChanges();
        
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}