using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;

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

        UiHelpers.DrawHeader();
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}