using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class DeleteCustomerScreen(Context context) : MenuScreen("Delete Customer", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        using var dbContext = AppDbContextFactory.GetDbContext();
        var customers = dbContext. Customers.Where(c => !c.Deleted).ToList();
        if (customers.Count <= 0) {
            WriteNotFoundMarkup("customer");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
        }


        var selectedCustomer = AnsiConsole.Prompt(new SelectionPrompt<Customer>()
                .Title("Select Customer")
                .AddChoices(customers)
                .UseConverter(r => $"[cyan]Room {r.Id}[/] - {r.FirstName}  {r.SurName}"));

        var bookingsIncludingCustomers = dbContext.Bookings.Include(b => b.Customer);

        if (bookingsIncludingCustomers.Any(b => b.Customer.Id == selectedCustomer.Id)) {
            AnsiConsole.MarkupLine("[red]This customer has active bookings and can't be marked for deletion![/]");
        } else {
            CustomerService.DeleteCustomer(dbContext, selectedCustomer);
            UiHelpers.WriteCustomerTable(selectedCustomer);
            AnsiConsole.MarkupLine("[green]Was marked for deletion![/]");
        }

        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}