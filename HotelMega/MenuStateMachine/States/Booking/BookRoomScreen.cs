using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class BookRoomScreen(Context context) : MenuScreen("Book Room", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var customers = dbContext.Customers.Where(c => !c.Deleted).ToList();
        if (customers.Count <= 0) {
            WriteNotFoundMarkup("customer");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
            return;
        }
        
        var selectedCustomer = AnsiConsole.Prompt(new SelectionPrompt<Customer>()
                .Title("Select Customer")
                .AddChoices(customers)
                .UseConverter(c => $"{c.FirstName} {c.SurName}"));
        
        var currentDate = DateTime.Now;
        var selectedDate = new DateTime(currentDate.Year, currentDate.Month, 1);
        var startDate = new DateTime();
        var endDate = new DateTime();
        while (startDate == default) {
            var selectedStartDate = SelectDateCalendar(selectedDate, true);
            if (selectedStartDate.Day < DateTime.Now.Day) {
                AnsiConsole.MarkupLine("[red]Can't choose a past date![/]");
                PauseForInput();
                continue;
            }

            startDate = selectedStartDate;
        }

        while (endDate == default) {
            var selectedEndDate = SelectDateCalendar(selectedDate, false);
            if (selectedEndDate < startDate) {
                AnsiConsole.MarkupLine("[red]Can't checkout before![/]");
                PauseForInput();
                continue;
            }

            endDate = selectedEndDate;
        }
        
        AnsiConsole.Clear();
        UiHelpers.DrawHeader();
        var totalGuests = AnsiConsole.Ask<int>("Total guests:");
        var availableRooms = BookingService.GetAvailableRooms(dbContext, startDate, endDate, totalGuests);
        if (availableRooms.Count == 0) {
            AnsiConsole.MarkupLine("[red]No rooms available for the selected dates and conditions![/]");
            AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
            Console.ReadKey(false);
            StateSelection = StateTransitions[0];
            base.RunState();
            return;
        }

        var selectedRoom = AnsiConsole.Prompt(new SelectionPrompt<Room>()
                .Title("Select Room")
                .AddChoices(availableRooms)
                .UseConverter(r => $"Room {r.Id} - {r.RoomType} ({(r.RoomType == RoomType.Single
                        ? "1 Bed plus 2 Possible Extra Beds"
                        : "2 Beds plus 2 Possible Extra Beds")})"));

        BookingService.CreateBooking(dbContext, selectedRoom, selectedCustomer, startDate, endDate, totalGuests);
        AnsiConsole.MarkupLine($"[green]Booking created for {selectedCustomer.FirstName} {selectedCustomer.SurName} in Room {selectedRoom.Id}![/]");
        PauseForInput();

        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }

    private DateTime SelectDateCalendar(DateTime selectedDate, bool selectingStartDate) {
        while (true) {
            Console.Clear();
            UiHelpers.DrawHeader();
            UiHelpers.RenderCalendar(selectedDate, selectingStartDate);
            switch (Console.ReadKey(true).Key) {
                case ConsoleKey.RightArrow:
                    selectedDate = selectedDate.AddDays(1);
                    continue;
                case ConsoleKey.LeftArrow:
                    selectedDate = selectedDate.AddDays(-1);
                    continue;
                case ConsoleKey.UpArrow:
                    selectedDate = selectedDate.AddDays(-7);
                    continue;
                case ConsoleKey.DownArrow:
                    selectedDate = selectedDate.AddDays(7);
                    continue;
                case ConsoleKey.Enter:
                    return selectedDate;
                case ConsoleKey.Escape:
                    StateSelection = StateTransitions[0];
                    base.RunState();
                    break;
            }
        }
    }
}