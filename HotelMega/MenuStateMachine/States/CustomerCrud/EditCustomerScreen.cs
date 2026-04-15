using System.Reflection;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class EditCustomerScreen(Context context) : MenuScreen("Edit Customer Screen", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        var appDbContext = AppDbContextFactory.GetDbContext();
        var customerIds = appDbContext.Customers.Select(c => c.Id);
        var selectedCustomerId = AnsiConsole.Prompt(new SelectionPrompt<int>()
            .Title("Select Customer")
            .AddChoices(customerIds));

        var selectedCustomer = appDbContext.Customers.First(c => c.Id == selectedCustomerId);
        var property = AnsiConsole.Prompt(new SelectionPrompt<PropertyInfo>()
            .AddChoices(selectedCustomer.GetType().GetProperties().Where(p =>
                !p.Name.Contains("Id", StringComparison.OrdinalIgnoreCase) && !p.Name.Contains("Deleted", StringComparison.OrdinalIgnoreCase)))
            .UseConverter(r => $"{r.Name}: {r.GetValue(selectedCustomer)}"));

        switch (property.Name) {
            case "FirstName":
                selectedCustomer.FirstName = AnsiConsole.Ask<string>("Customer new FirstName: ");
                AnsiConsole.MarkupLine($"[green]Customer {selectedCustomer.Id} now has FirstName: {selectedCustomer.FirstName}[/]");
                break;
            case "SurName":
                selectedCustomer.SurName = AnsiConsole.Ask<string>("Customer new Surname: ");
                AnsiConsole.MarkupLine($"[green]Customer {selectedCustomer.Id} now has Surname: {selectedCustomer.SurName}[/]");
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