using HotelMega.State;

namespace HotelMega.MenuStateMachine.States;

public class EditRoomScreen(Context context) : MenuScreen("Edit Room", context), IState {
    public override void EnterState() {
        Transitions = [new RoomRegisterScreen(Context)];
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}