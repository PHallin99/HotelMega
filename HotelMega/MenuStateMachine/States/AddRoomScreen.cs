using HotelMega.State;

namespace HotelMega.MenuStateMachine.States;

public class AddRoomScreen(Context context) : MenuScreen("Add Room", context), IState {
    public override void EnterState() {
        Transitions = [new RoomRegisterScreen(Context)];
        base.EnterState();
    }

    public override void RunState() {
        base.RunState();
        // TODO: Add Room to database Logic
    }

    public string GetName() {
        return MenuName;
    }
}