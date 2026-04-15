using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Services;
using HotelMega.State;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.Booking;

public class ViewBookingsScreen(Context context) : MenuScreen("View Bookings", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new BookingRegisterScreen(Context)];
    }

    public override void RunState() {
        var dbContext = AppDbContextFactory.GetDbContext();
        var bookings = BookingService.GetAllBookings(dbContext);

        if (bookings.Count == 0) {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[yellow]No bookings found.[/]");
        } else {
            var table = new Table()
                .AddColumn("Id")
                .AddColumn("Room")
                .AddColumn("Customer")
                .AddColumn("Start")
                .AddColumn("End")
                .AddColumn("CheckIn")
                .AddColumn("CheckOut");

            foreach (var booking in dbContext.Bookings.Include(b => b.Customer).Include(booking => booking.Room).OrderBy(b => b.StartDate)) {
                table.AddRow(
                    booking.Id.ToString(),
                    $"Room {booking.Room.Id}",
                    $"{booking.Customer.FirstName} {booking.Customer.SurName}",
                    booking.StartDate.ToString("yyyy-MM-dd"),
                    booking.EndDate.ToString("yyyy-MM-dd"),
                    booking.CheckInDate == default ? "[grey]---[/]" : booking.CheckInDate.ToString("yyyy-MM-dd"),
                    booking.CheckOutDate == default ? "[grey]---[/]" : booking.CheckOutDate.ToString("yyyy-MM-dd")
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