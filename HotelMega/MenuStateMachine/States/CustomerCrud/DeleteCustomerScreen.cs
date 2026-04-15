using HotelMega.Data;
using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.Models;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class DeleteCustomerScreen(Context context) : MenuScreen("Delete Customer", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLineInterpolated($"[green]{MenuName} Entered![/]");
        StateTransitions = [new CustomerRegisterScreen(Context)];
    }

    public override void RunState() {
        var appDbContext = AppDbContextFactory.GetDbContext();
        var customers = appDbContext.Customers.ToList();
        var selectedCustomer = AnsiConsole.Prompt(new SelectionPrompt<Customer>()
            .Title("Select Customer")
            .AddChoices(customers)
            .UseConverter(r => $"[cyan]Room {r.Id}[/] - {r.FirstName}  {r.SurName}"));

        selectedCustomer.Deleted = true;
        AnsiConsole.MarkupLine($"Customer {selectedCustomer.FirstName} {selectedCustomer.SurName} was marked as deleted!");
        appDbContext.SaveChanges();
        
        StateSelection = StateTransitions[0];
        base.RunState();
    }

    public string GetName() {
        return MenuName;
    }
}