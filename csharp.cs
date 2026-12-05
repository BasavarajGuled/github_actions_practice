// adding the comment to run the ci pipeline
// check code for linting now it will start for looking unused variables
// testing again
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
