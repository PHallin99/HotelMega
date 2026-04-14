using HotelMega.State;

namespace HotelMega.MenuStateMachine.States;

public class RoomRegisterScreen(Context context) : MenuScreen("Room Registering Screen", context), IState {
    public override void EnterState() {
        Transitions = [new AddRoomScreen(Context), new EditRoomScreen(Context), new StartMenuScreen(Context)];
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}