internal class RaspberryPi
{
    private const string Model = "Raspberry Pi 5";
    private bool _powerOn;
    private bool _loggedIn;
    private string _userName ="";
    private string _password ="";
    private DateTime _powerOnSince;

    public void Start()
    {
        ReadInput();
        PrintInfo();
    }

    private void ReadInput()
    {
        Console.WriteLine("Power on? y/n");
        string powerAnswer = Console.ReadLine()!.Trim().ToLower();
        if (powerAnswer == "y")
        {
            _powerOn = true;
            _powerOnSince = DateTime.Now;
            AskToLogIn();
            
        }
        else
        {
            Console.WriteLine("Not everyday is Pi day.");
        }
    }

    private void PrintInfo()
    {
        if(_powerOn){

        Console.WriteLine("****************");
        Console.WriteLine("Device Status");
        Console.WriteLine("Device Model: {0}", Model);
        Console.WriteLine("Device is on");
        Console.WriteLine("Power on since: {0}", _powerOnSince);
        Console.WriteLine(
            _loggedIn
            ? $"Current user logged in: {_userName}"
            : "No user currently logged in"
        );

            if(_loggedIn){
                string masked = new string('*', _password.Length);
                Console.WriteLine("Password for {0} is hidden {1}", _userName, masked);
            }

        } else
        {
            Console.WriteLine("Device is off");
        }
    }


    private void AskToLogIn()
    {
    Console.WriteLine("Do you want to log in? (y/n)");
    string answer = Console.ReadLine()!.Trim().ToLower();

    if (answer == "y")
    {
        LogInMenu();
    }
    else
        {
        _loggedIn = false;
        Console.WriteLine("Continuing without logging in.");
        }
    }

    private void LogInMenu()
    {
        Console.WriteLine("Please enter the username");
        _userName = Console.ReadLine()!;
        Console.WriteLine("Enter the password for {0}", _userName);
        _password = Console.ReadLine()!;
        _loggedIn = true;
    }
}