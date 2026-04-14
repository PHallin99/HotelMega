using HotelMega.State;

namespace HotelMega.MenuStateMachine.States;

public class StartMenuScreen(Context context) : MenuScreen("Main Menu", context), IState {
    public override void EnterState() {
        Transitions = [new RoomRegisterScreen(Context), new ExitAppScreen(Context)];
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}