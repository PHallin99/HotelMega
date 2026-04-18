using HotelMega.Core;
using HotelMega.Data;
using HotelMega.MenuStateMachine.States;
using HotelMega.State;
using HotelMega.UI;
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
        AnsiConsole.MarkupLine("[yellow]・・・・・[/] Connecting database & Migrating [yellow]・・・・・[/]");
        using var dbContext = new AppDbContextFactory().CreateDbContext([]);
        HotelDatabase.MigrateAndSeed(dbContext);
        AnsiConsole.Clear();

        AnsiConsole.MarkupLine("[green]Migration Successful![/]");
        State?.EnterState();
        State?.RunState();
    }
}