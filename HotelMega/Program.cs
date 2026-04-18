using HotelMega.MenuStateMachine.StatePattern;

namespace HotelMega;

public static class Program {
    private static void Main(string[] args) {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        MenuStateContext.CreateInstance().StartContext();
    }
}