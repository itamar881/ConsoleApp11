using System.Text.
    
    ;
namespace ConsoleApp11
{
    internal class Program
    {
     static void Main(String[] args)
        {
            Todo task = new Todo
            {
                UserId = 1,
                Id = 1,
                Title = "Buy groceries",
                Completed = false,
            };
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
            string jsonString = JsonSerializer.Serialize(task, options);
            Console.WriteLine(jsonString);  
        }
    }
}