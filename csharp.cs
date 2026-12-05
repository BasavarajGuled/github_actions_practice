// just testing again with .net version installation
// running the build ds
namespace GitHubCICDDemo;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("GitHub CI/CD Test Started!");

        int result = AddNumbers(10, 20);
        int i = 0;

        Console.WriteLine($"Addition Result: {result}");

        Console.WriteLine("Application executed successfully!");
    }

    public static int AddNumbers(int a, int b)
    {
        return a + b;
    }
}
