using System.Reflection;
using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class EditCustomerScreen(Context context) : MenuScreen("Edit Customer Screen", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        using var appDbContext = AppDbContextFactory.GetDbContext();
        var customers = appDbContext.Customers.Where(c => !c.Deleted).ToList();
        if (customers.Count <= 0) {
            WriteNotFoundMarkup("customer");
            PauseForInput();
            StateSelection = StateTransitions[0];
            base.RunState();
        }

        var selectedCustomer = AnsiConsole.Prompt(new SelectionPrompt<Customer>()
                .Title("Select Customer")
                .AddChoices(customers)
                .UseConverter(c => $"{c.Id} - {c.FirstName} {c.SurName}"));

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

        PauseForInput();
        appDbContext.SaveChanges();
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}