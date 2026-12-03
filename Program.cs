namespace Constructors_Brown_Jeffrey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Make game object with my favorite game
            Game zelda = new Game("Zelda", "Fantasy RPG");
            //print my title and genre
            Console.WriteLine($"Title: {zelda.title}");
            Console.WriteLine($"Genre: {zelda.genre}");
            //Make game object with no values
            Game g = new Game();
            //print default title and genre
            Console.WriteLine($"Title: {g.title}");
            Console.WriteLine($"Genre: {g.genre}");
        }
    }
}
