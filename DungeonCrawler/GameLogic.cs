namespace DungeonCrawler;
class GameLogic
{
    public void Start()
    {
        Map map = new();
        map.Initialise();
        Entity.Player player = new();
        bool notExit = true;
        while (notExit)
        {
            int x = player.GetPositionX();
            int y = player.GetPositionY();
            int discoveryValue = map.Discovery(x, y);
            Console.WriteLine($"Discovery Value = {discoveryValue}");
            (bool N, bool E, bool S, bool W) = map.GetAvailableDirections(x, y);
            Console.WriteLine("Directions available: ");
            if (N) Console.Write("North ");
            if (E) Console.Write("East ");
            if (S) Console.Write("South ");
            if (W) Console.Write("West ");
            Console.WriteLine("\nUse WASD to move: ");
            ConsoleKeyInfo keyInfo = new ConsoleKeyInfo();
            keyInfo = Console.ReadKey();
            Console.WriteLine("\n-----------------");
            switch (keyInfo.Key)
            {
                case ConsoleKey.W:
                    if (N) Console.WriteLine($"\n\nPlayer moving in direction: {player.Move('N')}\n");
                    else Console.WriteLine("\n\nYou walk into a Wall\n");
                    break;
                case ConsoleKey.D:
                    if (E) Console.WriteLine($"\n\nPlayer moving in direction: {player.Move('E')}\n");
                    else Console.WriteLine("\n\nYou walk into a Wall\n");
                    break;
                case ConsoleKey.S:
                    if (S) Console.WriteLine($"\n\nPlayer moving in direction: {player.Move('S')}\n");
                    else Console.WriteLine("\n\nYou walk into a Wall\n");
                    break;
                case ConsoleKey.A:
                    if (W) Console.WriteLine($"\n\nPlayer moving in direction: {player.Move('W')}\n");
                    else Console.WriteLine("\n\nYou walk into a Wall\n");
                    break;
            }
        }
    }
}
