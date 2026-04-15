using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class GetRoomsScreen(Context context) : MenuScreen("Get Rooms", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new RoomRegisterScreen(Context)];
    }

    public override void RunState() {
        var selectionPrompt = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Get Rooms")
            .AddChoices("Get Specific Room", "Get All Rooms"));

        var dbContext = AppDbContextFactory.GetDbContext();
        if (selectionPrompt == "Get Specific Room") {
            var rooms = dbContext.Rooms;
            var selectedRoom = AnsiConsole.Prompt(new SelectionPrompt<Room>()
                .Title("Select Room")
                .AddChoices(rooms)
                .UseConverter(r => $"[cyan]Room {r.Id}[/] - {r.Beds} beds - {(r.IsOutOfOrder ? "[red]Out of Order[/]" : "[green]Available[/]")}"));

            var table = new Table()
                .AddColumn("Id")
                .AddColumn("Room Type")
                .AddColumn("Beds:")
                .AddColumn("Booked Now")
                .AddColumn("Out of order");

            table.AddRow("Id", selectedRoom.Id.ToString());
            table.AddRow("Room Type", selectedRoom.RoomType.ToString());
            table.AddRow("Beds", selectedRoom.Beds.ToString());
            table.AddRow("Booked Now", selectedRoom.IsBooked ? "Yes" : "No");
            table.AddRow("Out of order", selectedRoom.IsOutOfOrder ? "Yes" : "No");

            AnsiConsole.Write(table);
        } else {
            var rooms = RoomService.GetAllRooms(dbContext);
            if (rooms.Count <= 0) {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine("[yellow]No rooms were found in the database. Please register one first![yellow]");
                AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
                Console.ReadKey(false);
            }

            var table = new Table()
                .AddColumn("Id")
                .AddColumn("Room Type")
                .AddColumn("Beds")
                .AddColumn("Booked Now")
                .AddColumn("Out of order");

            foreach (var room in rooms) {
                table.AddRow(
                    room.Id.ToString(),
                    room.RoomType.ToString(),
                    room.Beds.ToString(),
                    room.IsBooked ? "Yes" : "No",
                    room.IsOutOfOrder ? "Yes" : "No"
                );
            }

            AnsiConsole.Write(table);
        }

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