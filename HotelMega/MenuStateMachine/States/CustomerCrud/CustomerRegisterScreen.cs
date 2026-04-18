using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;
using HotelMega.UI;

namespace HotelMega.MenuStateMachine.States.CustomerCrud;

public class CustomerRegisterScreen(Context context) : MenuScreen("Customer Registration", context), IState {
    public override void EnterState() {
        StateTransitions = [
            new AddCustomerScreen(Context),
            new EditCustomerScreen(Context),
            new GetCustomerScreen(Context),
            new DeleteCustomerScreen(Context),
            new StartMenuScreen(Context),
        ];

        UiHelpers.DrawHeader();
        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}