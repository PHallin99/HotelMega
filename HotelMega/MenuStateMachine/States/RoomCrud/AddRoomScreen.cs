using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class AddRoomScreen(Context context) : MenuScreen("Add Room", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        var roomType = AnsiConsole.Prompt(new SelectionPrompt<RoomType>()
                .Title("Select Room Type")
                .AddChoices(Enum.GetValues<RoomType>()));

        var baseBeds = roomType == RoomType.Single ? 1 : 2;
        var newRoom = new Room(baseBeds) { RoomType = roomType };
        
        using var dbContext = AppDbContextFactory.GetDbContext();
        RoomService.AddRoom(dbContext, newRoom);
        AnsiConsole.MarkupLine($"[green]New {roomType} room with {baseBeds} beds added![/]");
        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}