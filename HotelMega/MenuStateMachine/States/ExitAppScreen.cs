using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using Spectre.Console;

namespace HotelMega.MenuStateMachine.States;

public class ExitAppScreen(Context context) : MenuScreen("Exit App", context), IState {
    public override void EnterState() {
        AnsiConsole.MarkupLine("[green]Exiting app...[/]");
    }

    public override void RunState() {
    }

    public override void ExitState() {
    }

    public string GetName() {
        return MenuName;
    }
}