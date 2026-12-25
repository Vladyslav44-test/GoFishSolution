using System;
using System.Collections.Generic;
using System.Text;

namespace GoFish
{
    internal class Program
    {
        /// <summary>
        /// The GameController to manage the game
        /// </summary>
        private static GameController gameController;

        /// <summary>
        /// Play a game of Go Fish!
        /// </summary>
        static void Main(string[] args)
        {
            Console.Write("Enter your name: ");
            string humanPlayerName = Console.ReadLine();
            Console.Write("Enter the number of computer opponents: ");
            int opponentsCount;
            while ((!int.TryParse(Console.ReadKey().KeyChar.ToString(), out opponentsCount)) || (opponentsCount < 1) || (opponentsCount > 4))
            {
                Console.WriteLine("Please enter a number from 1 to 4");
            }
            List<string> opponentsNames = new List<string>();
            for (int i = 0; i < opponentsCount; i++) opponentsNames.Add($"Computer #{i + 1}");
            gameController = new GameController(humanPlayerName, opponentsNames);
            Console.WriteLine( Environment.NewLine + "Welcome to the game, " + humanPlayerName);
            while (true)
            {
                Console.WriteLine(gameController.Status);
                while (!gameController.GameOver)
                {
                    gameController.NextRound(PromptForAnOpponent(), PromptForAValue());
                    Console.WriteLine(gameController.Status + Environment.NewLine);
                    if (gameController.GameOver)
                    {
                        Console.Write("Press Q to quit, or any other key for a new game: ");
                        if (Console.ReadKey().KeyChar.ToString().ToUpper() == "Q") return;
                        else
                        {
                            gameController.NewGame();
                            Console.WriteLine();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Prompt the human player for a card value in their hand
        /// </summary>
        /// <returns>The value to ask for</returns>
        private static Values PromptForAValue()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Prompt the human player for an opponent to ask for a card
        /// </summary>
        /// <returns>The opponent to ask</returns>
        private static Player PromptForAnOpponent()
        {
            throw new NotImplementedException();
        }
    }
}
