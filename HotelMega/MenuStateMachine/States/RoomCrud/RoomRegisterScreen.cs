using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;

namespace HotelMega.MenuStateMachine.States.RoomCrud;

public class RoomRegisterScreen(Context context) : MenuScreen("Room Registration", context), IState {
    public override void EnterState() {
        StateTransitions = [
            new AddRoomScreen(Context),
            new EditRoomScreen(Context),
            new GetRoomsScreen(Context),
            new DeleteRoomScreen(Context),
            new StartMenuScreen(Context),
        ];

        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}