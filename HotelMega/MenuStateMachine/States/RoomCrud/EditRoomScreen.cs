using System.Reflection;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class EditRoomScreen(Context context) : MenuScreen("Edit Room", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        using var appDbContext = AppDbContextFactory.GetDbContext();
        var roomIds = appDbContext.Rooms.ToList();
        var selectedRoom = AnsiConsole.Prompt(new SelectionPrompt<Room>()
                .Title("Select Room")
                .AddChoices(roomIds)
                .UseConverter(r => $"{r.Id} - {r.RoomType} ({r.Beds} beds)"));

        var property = AnsiConsole.Prompt(new SelectionPrompt<PropertyInfo>()
                .AddChoices(selectedRoom.GetType().GetProperties().Where(p =>
                        !p.Name.Contains("Id", StringComparison.OrdinalIgnoreCase) &&
                        !p.Name.Contains("IsBooked", StringComparison.OrdinalIgnoreCase) &&
                        !p.Name.Contains("Beds", StringComparison.CurrentCultureIgnoreCase) &&
                        !p.Name.Contains("Booking", StringComparison.CurrentCultureIgnoreCase)))
                .UseConverter(r => $"{r.Name}: {r.GetValue(selectedRoom)}"));

        switch (property.Name) {
            case "RoomType":
                var newRoomType = AnsiConsole.Prompt(new SelectionPrompt<RoomType>()
                        .Title("Select Room Type")
                        .AddChoices(Enum.GetValues<RoomType>()));

                selectedRoom.RoomType = newRoomType;
                selectedRoom.Beds = selectedRoom.RoomType == RoomType.Single ? 1 : 2;
                AnsiConsole.MarkupLine($"[green]Room now has {selectedRoom.Beds} total beds[/]");
                break;
            case "IsOutOfOrder":
                selectedRoom.IsOutOfOrder = AnsiConsole.Confirm("Should room be out of order?", false);
                break;
            case "Deleted":
                selectedRoom.Deleted = AnsiConsole.Confirm("Should room be deleted?", false);
                break;
        }

        appDbContext.SaveChanges();
        AnsiConsole.MarkupLine("[green] Your edited room:[/]");
        UiHelpers.WriteRoomTable(selectedRoom);
        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}