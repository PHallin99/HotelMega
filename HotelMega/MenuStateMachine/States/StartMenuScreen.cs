using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.MenuStateMachine.States.Booking;
using HotelMega.MenuStateMachine.States.CustomerCrud;
using HotelMega.MenuStateMachine.States.RoomCrud;
using HotelMega.State;

namespace HotelMega.MenuStateMachine.States;

public class StartMenuScreen(Context context) : MenuScreen("Main Menu", context), IState {
    public override void EnterState() {
        StateTransitions = [new BookingRegisterScreen(Context), new RoomRegisterScreen(Context), new CustomerRegisterScreen(Context), new ExitAppScreen(Context)];
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}