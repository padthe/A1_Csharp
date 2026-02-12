internal class Album
{
    private string _albumName = "";
    private string _artistName = "";
    private int _numberOfTracks;

    public void Start()
    {
        ReadInput();
        PrintInfo();
    }

    private void ReadInput()
    {   
        Console.WriteLine("****************************************");
        Console.WriteLine("What is the name of your favorite album?");
        _albumName = Console.ReadLine()!;
       
        Console.WriteLine("What is the name of the artist or band that made that album?");
        _artistName = Console.ReadLine()!;
       
        Console.WriteLine("How many tracks are in that album?");
        _numberOfTracks = int.Parse(Console.ReadLine()!);
    }

    private void PrintInfo()
    {
        Console.WriteLine("***** Album Info *****");
        Console.WriteLine("Album name: {0}", _albumName);
        Console.WriteLine("Artist/Band: {0}", _artistName);
        Console.WriteLine("Amount of tracks: {0}", _numberOfTracks);
        Console.WriteLine("Enjoy Listening!");
        Console.WriteLine("**********");
    }
}