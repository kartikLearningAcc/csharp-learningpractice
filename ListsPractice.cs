// ListPractice.cs
using System.Formats.Tar;
using Microsoft.VisualBasic;

namespace MyApp;

public static class ListPractice
{
    public static void Run()
    {
        // List<T> with T = string
        List<string> tasks = ["Setup SDK", "Learn C#", "Build API"];

        tasks.Add("Write tests");
        Console.WriteLine($"Count: {tasks.Count}");
        Console.WriteLine($"First: {tasks[0]}");
        foreach(var taskvarforeach in tasks)
        {
            System.Console.WriteLine($"{taskvarforeach}");
        }
    // another format for listzs
    var names =new  List<string>{"scot","amith","pratek"};
    foreach(var name in names)
        {
            System.Console.WriteLine($"{name}");
        }
        System.Console.WriteLine("arrays example");
        var arraynamevar= new string[]{"ali","mouin","saquib"};
        foreach(string arraynames in arraynamevar)
        {
            System.Console.WriteLine($"{arraynames}");
        }   
        arraynamevar=[..arraynamevar,"damian"];

        // Specify the data source.
int[] scores = [97, 92, 81, 60];

// Define the query expression.
IEnumerable<int> scoreQuery =
    from score in scores
    where score > 80
    select score;

// Execute the query.
foreach (var i in scoreQuery)
{
    Console.Write(i + " ");
}

// Output: 97 92 81
    }
    
}