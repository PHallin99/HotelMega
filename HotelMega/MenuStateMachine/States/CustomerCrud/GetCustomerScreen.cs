using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.Services;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class GetCustomerScreen(Context context) : MenuScreen("Get Customer", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        var selectionPrompt = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Get Customers")
                .AddChoices("Get Specific Customer", "Get All Customers"));

        using var dbContext = AppDbContextFactory.GetDbContext();
        if (selectionPrompt == "Get Specific Customer") {
            var customers = dbContext.Customers.Where(c => !c.Deleted).ToList();
            var selectedCustomer = AnsiConsole.Prompt(new SelectionPrompt<Customer>()
                    .Title("Select Customer")
                    .AddChoices(customers)
                    .UseConverter(c => $"{c.Id} - {c.FirstName} {c.SurName}"));

            UiHelpers.WriteCustomerTable(selectedCustomer);
        } else {
            var customers = CustomerService.GetAllCustomers(dbContext);
            if (customers.Count <= 0) {
                WriteNotFoundMarkup("customer");
                PauseForInput();
                StateSelection = StateTransitions[0];
                base.RunState();
            }

            UiHelpers.WriteCustomersTable(customers);
        }

        PauseForInput();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}