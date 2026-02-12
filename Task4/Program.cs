using System;

internal class Program
{
    static void Main(string[] args)
    {
        PrepareConsoleLook();
        RaspberryPi raspberryPi = new RaspberryPi();
        raspberryPi.Start();
    }

    static void PrepareConsoleLook()
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Title = "Raspb  erry Pi Simulator";
    }

}