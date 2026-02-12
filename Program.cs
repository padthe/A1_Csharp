
internal class Program
{
    static void Main(string[] args)
    {

        PrepareConsoleLook();

        Console.WriteLine("---Starting the Pet program---");
        Pet pet = new Pet();
        pet.Start();
        Console.WriteLine("");

        Console.WriteLine("---Starting the Album program---");
        Album album = new Album();
        album.Start();
        Console.WriteLine("");

        Console.WriteLine("---Starting Ticket seller program---");
        TicketSeller ticketSeller = new TicketSeller();
        ticketSeller.Start();

        
    }

    static void PrepareConsoleLook()
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Title = "My first C# program!";
    }
}
