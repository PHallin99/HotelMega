using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Services;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class GetCustomerScreen(Context context) : MenuScreen("Get Customer Screen", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        var selectionPrompt = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Get Customers")
            .AddChoices("Get Specific Customer", "Get All Customers"));

        var dbContext = AppDbContextFactory.GetDbContext();
        if (selectionPrompt == "Get Specific Customer") {
            var customerIds = CustomerService.GetAllCustomers(dbContext).Select(c => c.Id);
            var customerId = AnsiConsole.Prompt(new SelectionPrompt<int>()
                .Title("Select Customer")
                .AddChoices(customerIds));

            var customer = CustomerService.GetCustomer(dbContext, customerId);
            var table = new Table()
                .AddColumn("Id")
                .AddColumn("FirstName")
                .AddColumn("Surname")
                .AddColumn("Deleted");

            table.AddRow("Id", customer.Id.ToString());
            table.AddRow("FirstName", customer.FirstName);
            table.AddRow("Surname", customer.SurName);
            table.AddRow("Deleted", customer.Deleted ? "Yes" : "No");

            AnsiConsole.Write(table);
        } else {
            var customers = CustomerService.GetAllCustomers(dbContext);
            if (customers.Count <= 0) {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine("[yellow]No customers were found in the database. Please register one first![yellow]");
                AnsiConsole.MarkupLine(ProgramConstants.ConsoleMessages.PressAnyKey);
                Console.ReadKey(false);
            }

            var table = new Table()
                .AddColumn("Id")
                .AddColumn("First Name")
                .AddColumn("Surname")
                .AddColumn("Deleted");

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