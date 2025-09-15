using System;

namespace LINQ_Garrison_Jonae
{
    // Program.cs
    class Program
    {
        static void Main(string[] args)
        {
            // Create an array of Games called games, initialize it with 10 games.
            // Make sure one title is "Minecraft".
            Game[] games = new Game[10]
            {
            new Game("Minecraft", 'E', "Sandbox"),
            new Game("The Legend of Zelda", 'E', "Action-Adventure"),
            new Game("Grand Theft Auto V", 'M', "Action-Adventure"),
            new Game("Call of Duty", 'M', "First-Person Shooter"),
            new Game("Overwatch", 'T', "First-Person Shooter"),
            new Game("Super Mario Odyssey", 'E', "Platformer"),
            new Game("Fortnite", 'T', "Battle Royale"),
            new Game("Dark Souls", 'T', "Action RPG"),
            new Game("FIFA 23", 'E', "Sports"),
            new Game("Genshin Impact", 'T', "Action RPG")
            };

            // Add a T-Rated game if one doesn't exist
            if (!games.Any(g => g.Esrb == 'T'))
            {
                Console.WriteLine("Adding T-rated game.");
                games = games.Append(new Game("Cyberpunk 2077", 'T', "Action RPG")).ToArray();
            }

            // Add an E-Rated Action game if one doesn't exist
            if (!games.Any(g => g.Esrb == 'E' && g.Genre == "Action"))
            {
                Console.WriteLine("Adding E-rated Action game.");
                games = games.Append(new Game("LEGO Star Wars", 'E', "Action")).ToArray();
            }

            Console.WriteLine("--- Short Games ---");
            // Write a LINQ Query to get all games with less than 9 characters in the title
            var shortGames = from game in games
                             where game.Title.Length < 9
                             // Use select to print, "Game Title: <game.Title>.ToUpper()"
                             select $"Game Title: {game.Title.ToUpper()}";

            // Loop through and print each element in shortGames
            foreach (var gameTitle in shortGames)
            {
                Console.WriteLine(gameTitle);
            }

            Console.WriteLine("\n--- Minecraft Game Properties ---");
            // Write a LINQ method query to find the game "Minecraft"
            var mineCraft = games.FirstOrDefault(game => game.Title == "Minecraft");

            // Print all the game properties of mineCraft
            if (mineCraft != null)
            {
                Console.WriteLine($"Title: {mineCraft.Title}, ESRB: {mineCraft.Esrb}, Genre: {mineCraft.Genre}");
            }
            else
            {
                Console.WriteLine("Minecraft not found.");
            }

            Console.WriteLine("\n--- T Rated Games ---");
            // Create a var named tRated and select the titles where the esrb rating is 'T'
            var tRated = from game in games
                         where game.Esrb == 'T'
                         select game.Title;

            // Loop through tRated and print each element to console
            foreach (var title in tRated)
            {
                Console.WriteLine(title);
            }

            Console.WriteLine("\n--- E Rated Action Games ---");
            // Create a var called eRatedAction and select the titles where the esrb rating is 'E' and genre is "Action"
            var eRatedAction = from game in games
                               where game.Esrb == 'E' && game.Genre == "Action"
                               select game.Title;

            // Loop through eRatedAction and print each element to console
            foreach (var title in eRatedAction)
            {
                Console.WriteLine(title);
            }
        }
    }
}