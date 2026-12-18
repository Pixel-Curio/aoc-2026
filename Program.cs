internal partial class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("");
        Console.WriteLine("************************");
        Console.WriteLine("Advent of Code Puzzle 2A");
        Console.WriteLine("************************");
        Console.WriteLine("");

        using var reader = new StreamReader("inputs/2a.txt");
        int value;

        while ((value = reader.Read()) != -1)
        {
            char character = (char)value;
            Console.Write(character);
        }
    }
}
