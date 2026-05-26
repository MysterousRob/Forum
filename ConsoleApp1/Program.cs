using System;
using ClassLibrary1;
using ClassLibrary1.Services;

namespace ForumApp
{
    class Program
    {
        static void Main()
        {
            var forum = new Forum();
            var stats = new ForumStatistics(forum);

            var user1 = new User("abc", forum, subAll: true);
            var user2 = new User("xyz", forum, subOwn: true);

            Console.WriteLine("--- Adding Q23 ---");
            forum.AddQuestion("Q23", "abc", "Jak działa C#?");

            Console.WriteLine("\n--- Adding A42 ---");
            forum.AddAnswer("A42", "Q23", "xyz", "C# to super język.");

            Console.WriteLine("\n--- Displaying Stats ---");
            stats.PrintStats();

            Console.ReadLine();
        }
    }
}