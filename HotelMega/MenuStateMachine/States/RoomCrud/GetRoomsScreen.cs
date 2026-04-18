using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class GetRoomsScreen(Context context) : MenuScreen("Get Rooms", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        var selectionPrompt = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Get Rooms")
                .AddChoices("Get Specific Room", "Get All Rooms"));

        using var dbContext = AppDbContextFactory.GetDbContext();
        if (selectionPrompt == "Get Specific Room") {
            var rooms = dbContext.Rooms;
            if (!rooms.Any()) {
                WriteNotFoundMarkup("room");
            }

            var selectedRoom = AnsiConsole.Prompt(new SelectionPrompt<Room>()
                    .Title("Select Room")
                    .AddChoices(rooms)
                    .UseConverter(r => $"[cyan]Room {r.Id}[/] - {r.Beds} beds - {(r.IsOutOfOrder ? "[red]Out of Order[/]" : "[green]Available[/]")}"));

            UiHelpers.WriteRoomTable(selectedRoom);
        } else {
            var rooms = RoomService.GetAllRooms(dbContext);
            if (rooms.Count <= 0) {
                WriteNotFoundMarkup("room");
                StateSelection = StateTransitions[0];
                base.RunState();
            }

            UiHelpers.WriteRoomsTable(rooms);
        }

        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}