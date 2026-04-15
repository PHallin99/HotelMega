using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class AddRoomScreen(Context context) : MenuScreen("Add Room", context), IState {
    public override void EnterState() {
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        var roomType = AnsiConsole.Prompt(new SelectionPrompt<RoomType>()
            .Title("Select Room Type")
            .AddChoices(Enum.GetValues<RoomType>()));

        var baseBeds = roomType == RoomType.Single ? 1 : 2;
        var maxExtraBeds = roomType == RoomType.Single ? 1 : 2;

        var extraBeds = AnsiConsole.Prompt(
            new SelectionPrompt<int>()
                .Title($"How many EXTRA beds? (Room has {baseBeds} base beds)")
                .AddChoices(Enumerable.Range(0, maxExtraBeds + 1).ToArray()));

        var totalBeds = baseBeds + extraBeds;
        var newRoom = new Room(totalBeds) { RoomType = roomType };

        RoomService.AddRoom(AppDbContextFactory.GetDbContext(), newRoom);
        AnsiConsole.MarkupLine($"[green]New {roomType} room with {totalBeds} beds added![/]");
        AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
        Console.ReadKey(false);
        AnsiConsole.Clear();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}