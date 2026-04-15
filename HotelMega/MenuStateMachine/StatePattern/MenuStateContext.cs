using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.States;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.StatePattern;

public class MenuStateContext : Context {
    public static MenuStateContext CreateInstance() {
        var context = new MenuStateContext();
        context.SetState(new StartMenuScreen(context));
        return context;
    }

    public override void StartContext() {
        AnsiConsole.MarkupLine("[green]App Started Successfully![/]");
        AnsiConsole.MarkupLine($"[yellow]{ProgramConstants.ConsoleMessages.PressAnyKey}[/]");
        Console.ReadKey(false);
        AnsiConsole.Clear();

        HotelDatabase.MigrateAndSeed(AppDbContextFactory.GetDbContext());
        AnsiConsole.MarkupLine("[green]Migration Successful![/]");
        State?.EnterState();
        State?.RunState();
    }
}