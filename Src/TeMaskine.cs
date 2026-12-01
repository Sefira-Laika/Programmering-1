using System;

namespace TeMaskine
{
    class Program
    {
        record struct InputData
        {
            public int time = -1; //Unit: minutes
            public int sugarCubes = -1; //Amount of cubes equivalent in powder.
            public int temperature = -1; // degrees celcius
            public float milk = -1; //Ratio: 1 = all milk, 0 = no milk
            public bool teaInserted = false; //Tea sachet is inserted (Pretend sensor)
            public InputData() { }

            public override string ToString() { return $"time: {time}\nsugarCubes: {sugarCubes}\ntemperature: {temperature}\nmilk: {milk}\nteaInserted {teaInserted}"; }
        }
        static int currentTemperatureDebugStep = 5;
        static int currentTemperature = 22;
        static bool heating = false;
        static bool brewing = false;
        static int targetTemperature = 100;
        static void Main(string[] args)
        {
            InputData Input = UserInput();
            Console.WriteLine(Input);
            Heat(Input);
            Brew(Input);
            AddSugar(Input);
            Console.WriteLine("Tea has been brewed enjoy your tea.");
        }
        static void Heat(InputData Input)
        {
            Console.WriteLine($"Liquid mixture is {Input.milk * 300} ml of milk and {(1 - Input.milk) * 300} ml of water");
            Console.WriteLine($"Heating liquids to {Input.temperature}");
            SetTemperature(Input.temperature);
            Console.WriteLine($"Temperature: {currentTemperature}");
            int x;
            int y;
            while (heating)
            {
                Thread.Sleep(1000); //wait 1000 miliseconds
                (x, y) = Console.GetCursorPosition();
                Console.SetCursorPosition(0, y - 1);// move cursor up to override last line
                Console.WriteLine($"Temperature: {ReadTemperature()}");
            }
            return;
        }
        static void Brew(InputData Input)
        {
            Console.WriteLine($"Liquid mixture is {Input.milk * 300} ml of milk and {(1 - Input.milk) * 300} ml of water");
            Console.WriteLine($"Heating liquids to {Input.temperature}");
            SetTemperature(Input.temperature);
            Console.WriteLine($"Temperature: {currentTemperature}");
            int x;
            int y;
            while (heating)
            {
                Thread.Sleep(1000); //wait 1000 miliseconds
                (x, y) = Console.GetCursorPosition();
                Console.SetCursorPosition(0, y - 1);// move cursor up to override last line
                Console.WriteLine($"Temperature: {ReadTemperature()}");
            }
            string renderMinutes = Input.time.ToString("00");
            Console.WriteLine($"Brewing tea: {renderMinutes}:00");
            SetTimer(Input.time);
            while (brewing)
            {
                TimeSpan timer = ReadTimer();
                //pretending seconds are minutes
                renderMinutes = timer.Seconds.ToString("00");
                string renderSeconds = ((int)(timer.Milliseconds / 1000.0 * 60)).ToString("00");
                (x, y) = Console.GetCursorPosition();
                Console.SetCursorPosition(0, y - 1);// move cursor up to override last line
                Console.WriteLine($"Brewing tea: {renderMinutes}:{renderSeconds}");
            }

            return;
        }
        static void AddSugar(InputData Input)
        {
            if (Input.sugarCubes != 0) { Console.WriteLine($"Adding {Input.sugarCubes} sugar cubes and stirring..."); Thread.Sleep(1000); }
            return;
        }
        static TimeSpan ReadTimer()
        {
            DateTime currentTime = DateTime.Now;
            if (targetTime <= DateTime.Now) { brewing = false; return currentTime - currentTime; }
            else return targetTime - currentTime;
        }
        static DateTime targetTime;
        static void SetTimer(int minutes)
        {
            targetTime = DateTime.Now.AddSeconds(minutes);
            brewing = true;
            return;
        }
        static int ReadTemperature()
        {
            if (heating == true) currentTemperature = currentTemperature + currentTemperatureDebugStep;
            if (currentTemperature >= targetTemperature) { currentTemperature = targetTemperature;  heating = false; }
            return currentTemperature;
        }
        static void SetTemperature(int temperature)
        {
            heating = true;
            targetTemperature = temperature;
            return;
        }
        static InputData UserInput()
        {
            InputData Input = new InputData();
            Console.WriteLine("Hello, Please input brew time in minutes. It will be located on your tea box or packet. (Default 5 minutes)");
            try {Input.time = int.Parse(Console.ReadLine());} //read input string and convert to int. If it fails use value 5
            catch { Input.time = 5; Console.WriteLine("Defaulting to 5 minutes");}
            Console.WriteLine("Please input brewing temperature. It will be located on your tea box or packet. (Default 100 degrees)");
            try {Input.temperature = int.Parse(Console.ReadLine());} //read input string and convert to int. If it fails use value 100
            catch { Input.temperature = 100; Console.WriteLine("Defaulting to 100 degrees"); }
            Console.WriteLine("Attach tea bag by the label to the arm and press Enter.");
            ConsoleKeyInfo keyInfo = new ConsoleKeyInfo();
            bool teaPresence = false;
            while (keyInfo.Key != ConsoleKey.Enter || teaPresence == false)
            {//Read key inputs endlessly until enter is pressed and Tea is detected.
                keyInfo = Console.ReadKey();
                teaPresence = TeaPresence();
                if (keyInfo.Key == ConsoleKey.Enter & teaPresence == false) { Console.WriteLine("Tea not detected, try again."); }
            }
            Input.teaInserted = true; // tea has been inserted now.
            Input.milk = -1f;
            while (Input.milk < 0 || Input.milk > 1)
            {
                Console.WriteLine("Please input wanted milk percentage.");
                try { Input.milk = float.Parse(Console.ReadLine()) / 100f; } //read input string and convert to float.
                catch { Console.WriteLine("Invalid Input. Input a number between 0 and 100."); }
            }
            Console.WriteLine("Please input wanted sugar cubes (Default 0).");
            try { Input.sugarCubes = int.Parse(Console.ReadLine()); } //read input string and convert to int. If it fails use value 0
            catch { Input.sugarCubes = 0; Console.WriteLine("Defaulting to 0 cubes"); }
            return Input;

        }
        static bool TeaPresence() // No Sensor, so always true.
        { return true; }
  }
}
