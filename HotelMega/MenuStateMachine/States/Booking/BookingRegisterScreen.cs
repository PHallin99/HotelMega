using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;

namespace HotelMega.MenuStateMachine.States.Booking;

public class BookingRegisterScreen(Context context) : MenuScreen("Booking Registration", context), IState {
    public override void EnterState() {
        StateTransitions = [
            new ViewBookingsScreen(Context),
            new BookRoomScreen(Context),
            new CheckInScreen(Context),
            new CheckOutScreen(Context),
            new EditBookingScreen(Context),
            new DeleteBookingScreen(Context),
            new ReactivateBookingScreen(Context),
            new ViewInvoices(Context),
            new PayInvoiceScreen(Context),
            new StartMenuScreen(Context),
        ];

        UiHelpers.DrawHeader();
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}