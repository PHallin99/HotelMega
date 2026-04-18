using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States;

public class ExitAppScreen(Context context) : MenuScreen("Exit App", context), IState {
    public override void EnterState() {
        UiHelpers.DrawHeader();
        AnsiConsole.MarkupLine("[green]Exiting app...[/]");
        Environment.Exit(0);
    }

    public override void RunState() {
    }

    public override void ExitState() {
    }

    public string GetName() {
        return MenuName;
    }
}