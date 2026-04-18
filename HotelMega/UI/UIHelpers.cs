using System.Globalization;
using HotelMega.Core;
using HotelMega.Models;
using Spectre.Console;

namespace HotelMega.UI;

public static class UiHelpers {
    public static void WriteBookingTable(Booking booking) {
        var table = CreateBookingTable();
        PopulateBookingTableRows(table, booking);
        AnsiConsole.Write(table);
    }

    public static void WriteBookingsTable(ICollection<Booking> bookings) {
        var table = CreateBookingTable();

        foreach (var booking in bookings) {
            PopulateBookingTableRows(table, booking);
        }

        AnsiConsole.Write(table);
    }

    public static void WriteCustomerTable(Customer customer) {
        var table = CreateCustomerTable();
        table.AddRow(customer.Id.ToString(),
                customer.FirstName,
                customer.SurName,
                customer.Deleted ? "Yes" : "No");

        AnsiConsole.Write(table);
    }

    public static void WriteCustomersTable(ICollection<Customer> customers) {
        var table = CreateCustomerTable();

        foreach (var customer in customers) {
            table.AddRow(
                    customer.Id.ToString(),
                    customer.FirstName,
                    customer.SurName,
                    customer.Deleted
                            ? "Yes"
                            : "No"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void WriteRoomsTable(ICollection<Room> rooms) {
        var table = CreateRoomTable();
        foreach (var room in rooms) {
            table.AddRow(
                    room.Id.ToString(),
                    room.RoomType.ToString(),
                    room.Beds.ToString(),
                    room.Deleted ? "Yes" : "No"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void WriteRoomTable(Room room) {
        var table = CreateRoomTable();
        table.AddRow(
                room.Id.ToString(),
                room.RoomType.ToString(),
                room.Beds.ToString(),
                room.Deleted ? "Yes" : "No"
        );

        AnsiConsole.Write(table);
    }

    private static void PopulateBookingTableRows(Table table, Booking booking) {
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

    public static void WriteInvoicesTable(ICollection<Invoice> invoices) {
        var table = CreateInvoiceTable();

        foreach (var invoice in invoices) {
            table.AddRow(
                    invoice.Id.ToString(),
                    invoice.Price.ToString(CultureInfo.CurrentCulture),
                    invoice.PayDeadline.ToString("yyyy-MM-dd"),
                    invoice.IsPaid ? "Yes" : "No",
                    invoice.Deleted ? "Yes" : "No"
            );
        }

        AnsiConsole.Write(table);
    }

    public static void RenderCalendar(DateTime selectedDate, bool selectingStartDate) {
        var calendarContent = new StringWriter();
        calendarContent.WriteLine($"[red]{selectedDate:MMMM}[/]".ToUpper());
        calendarContent.WriteLine("Mån  Tis  Ons  Tor  Fre  Lör  Sön");
        calendarContent.WriteLine("─────────────────────────────────");

        var firstDayOfMonth = new DateTime(selectedDate.Year, selectedDate.Month, 1);
        var daysInMonth = DateTime.DaysInMonth(selectedDate.Year, selectedDate.Month);
        var startDay = (int)firstDayOfMonth.DayOfWeek;
        startDay = startDay == 0 ? 6 : startDay - 1;

        for (var i = 0; i < startDay; i++) {
            calendarContent.Write("     ");
        }

        for (var day = 1; day <= daysInMonth; day++) {
            calendarContent.Write(day == selectedDate.Day ? $"[green]{day,2}[/]   " : $"{day,2}   ");

            if ((startDay + day) % 7 == 0) {
                calendarContent.WriteLine();
            }
        }

        var panel = new Panel(calendarContent.ToString()) {
                Border = BoxBorder.Double,
                Header = new PanelHeader($"[red]{selectedDate:yyyy}[/]", Justify.Center),
        };

        AnsiConsole.Write(panel);
        Console.WriteLine();
        AnsiConsole.MarkupLine("\nUse Arrow Keys[blue]\u25C4 \u25B2 \u25BA \u25BC[/] to \nnavigate and [green]Enter[/] To choose.");
    }

    private static Table CreateBookingTable() {
        var table = new Table()
                .AddColumn("Id")
                .AddColumn("Room")
                .AddColumn("Customer")
                .AddColumn("Start")
                .AddColumn("End")
                .AddColumn("CheckIn")
                .AddColumn("CheckOut");

        return table;
    }

    private static Table CreateRoomTable() {
        var table = new Table()
                .AddColumn("Id")
                .AddColumn("Room Type")
                .AddColumn("Beds:")
                .AddColumn("Deleted");

        return table;
    }

    private static Table CreateCustomerTable() {
        var table = new Table()
                .AddColumn("Id")
                .AddColumn("First Name")
                .AddColumn("Surname")
                .AddColumn("Deleted");

        return table;
    }

    private static Table CreateInvoiceTable() {
        var table = new Table()
                .AddColumn("Id")
                .AddColumn("Price")
                .AddColumn("Pay Deadline")
                .AddColumn("Is Paid")
                .AddColumn("Deleted");

        return table;
    }

    public static void DrawHeader() {
        AnsiConsole.MarkupLine(ProgramConstants.HeaderAscii);
    }
}