namespace Inheritance_Morgan_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            FPS myGame = new FPS("Mature", "Call of Duty"); // Create an instance of the FPS class
            Console.WriteLine(myGame.Describe()); // Call the Describe method to get a description of the game
            myGame.PlayGame(); // Call the PlayGame method to simulate playing the game

        }
    }
}
