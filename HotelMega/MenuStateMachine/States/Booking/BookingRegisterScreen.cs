using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;

namespace HotelMega.MenuStateMachine.States.Booking;

public class BookingRegisterScreen(Context context) : MenuScreen("Booking Registering Screen", context),  IState {
    public override void EnterState() {
        StateTransitions = [new ViewBookingsScreen(Context), new BookRoomScreen(Context), new CheckInScreen(Context), new CheckOutScreen(Context), new StartMenuScreen(Context)];
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}