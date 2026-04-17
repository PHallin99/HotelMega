using HotelMega.MenuStateMachine.StatePattern;
using HotelMega.State;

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

        base.EnterState();
    }

    public string GetName() {
        return MenuName;
    }
}