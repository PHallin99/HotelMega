namespace HotelMega.Core;

public struct ProgramConstants {
    public const decimal PricePerBedPerNight = 200m;
    
    public struct ConsoleMessages {
        public const string PressAnyKey = "-- Press ANY KEY to run program --";
        public const string PressAnyKeyMarkup = "[yellow]-- Press ANY KEY to run program --[/]";
    }

    public const string HeaderAscii = """
                                       --      ___ ___         __         .__      _____                       
                                       --     /   |   \  _____/  |_  ____ |  |    /     \   ____   _________   
                                       --    /    ~    \/  _ \   __\/ __ \|  |   /  \ /  \_/ __ \ / ___\__  \  
                                       --    \    Y    (  <_> )  | \  ___/|  |__/    Y    \  ___// /_/  > __ \_
                                       --     \___|_  / \____/|__|  \___  >____/\____|__  /\___  >___  (____  /
                                       --           \/                  \/              \/     \/_____/     \/ 
                                       """;
}