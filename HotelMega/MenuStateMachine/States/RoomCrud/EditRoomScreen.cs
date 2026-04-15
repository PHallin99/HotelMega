using System.Reflection;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class EditRoomScreen(Context context) : MenuScreen("Edit Room", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        var appDbContext = AppDbContextFactory.GetDbContext();
        var roomIds = appDbContext.Rooms.Select(r => r.Id);
        var selectedRoomId = AnsiConsole.Prompt(new SelectionPrompt<int>()
            .Title("Select Room")
            .AddChoices(roomIds));

        var selectedRoom = appDbContext.Rooms.First(r => r.Id == selectedRoomId);
        var property = AnsiConsole.Prompt(new SelectionPrompt<PropertyInfo>()
            .AddChoices(selectedRoom.GetType().GetProperties().Where(p =>
                !p.Name.Contains("Id", StringComparison.OrdinalIgnoreCase) && !p.Name.Contains("IsBooked", StringComparison.OrdinalIgnoreCase)))
            .UseConverter(r => $"{r.Name}: {r.GetValue(selectedRoom)}"));

        switch (property.Name) {
            case "RoomType":
                var newRoomType = AnsiConsole.Prompt(new SelectionPrompt<RoomType>()
                    .Title("Select Room Type")
                    .AddChoices(Enum.GetValues<RoomType>()));

                selectedRoom.RoomType = newRoomType;
                break;
            case "Beds":
                var isSingleRoom = selectedRoom.RoomType == RoomType.Single;
                var maxExtraBeds = isSingleRoom ? 1 : 2;
                var baseBeds = isSingleRoom ? 1 : 2;
                var extraBeds = AnsiConsole.Prompt(new SelectionPrompt<int>()
                    .Title($"How many EXTRA beds? (Room has {baseBeds} starting beds)")
                    .AddChoices(Enumerable.Range(0, maxExtraBeds + 1).ToArray()));

                selectedRoom.Beds = baseBeds + extraBeds;
                AnsiConsole.MarkupLine($"[green]Room now has {selectedRoom.Beds} total beds[/]");
                break;
            case "IsOutOfOrder":
                selectedRoom.IsOutOfOrder = AnsiConsole.Confirm("Should room be out of order?", false);
                break;
        }

        appDbContext.SaveChanges();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}