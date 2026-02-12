
internal class TicketSeller
{
    private string _name = "";
    private decimal _price = 99.90m;
    private int _numberOfAdults;
    private int _numberOfChildren;
    private decimal _amountToPay;


    public void Start()
    {
        ReadInput();
        PrintReceipt();
    }

    private void ReadInput()
    {
        Console.WriteLine("What is your name?");
        _name = Console.ReadLine()!;
        Console.WriteLine("How many adults are you?");
        _numberOfAdults = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Okay, {0} amount of adult(s), and how many children?", _numberOfAdults);
        _numberOfChildren = int.Parse(Console.ReadLine()!);
    }

    private void PrintReceipt()
    {
        Console.WriteLine("Welcome, {0}. Below is your receipt",_name);
        _amountToPay = _numberOfAdults * _price + (_numberOfChildren * _price * 0.25m);
        Console.WriteLine("****** Your receipt ******");
        Console.WriteLine("Amount to pay = {0:0.00} sek", _amountToPay);
        Console.WriteLine("Welcome back!");
        Console.WriteLine("**********");
    }
}