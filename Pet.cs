internal class Pet
{
    private string _name;
    private int _age;
    private bool _isFemale;

    public void Start()
    {
        ReadInput();
        PrintInfo();
    }

    private void ReadInput()
    {
        Console.WriteLine("What is the name of your pet?");
        _name = Console.ReadLine()!;

        Console.WriteLine("What is {0}'s age?", _name);
        _age = int.Parse(Console.ReadLine()!);
        
        Console.WriteLine("Is {0} a female? y/n", _name);
        string checkForFemale = Console.ReadLine()!.Trim().ToLower(); 
        if(checkForFemale == "y")
        {
            _isFemale = true;
        } else
        {
            _isFemale = false;
        }

    }

    private void PrintInfo()
    {
        Console.WriteLine("**** Pet info ****");
        Console.WriteLine("Name: {0}. Age: {1}", _name, _age);
        
        if (_isFemale)
        {
            Console.WriteLine("{0} is a good girl!", _name);
        } else
        {
            Console.WriteLine("{0} is a good boy", _name);
        }
        Console.WriteLine("**********");
    }

    
}