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
                Console.Write(Environment.NewLine + "Please enter a number from 1 to 4: ");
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
                    Values valueToAskFor = PromptForAValue();
                    Player playerToAsk = PromptForAnOpponent();
                    gameController.NextRound(playerToAsk, valueToAskFor);
                    Console.WriteLine(Environment.NewLine + gameController.Status);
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
            Console.WriteLine("Your hand:");
            foreach (Card card in gameController.HumanPlayer.Hand.OrderBy(card => card.Suit).OrderBy(card => card.Value))
            {
                Console.WriteLine(card);
            }
            Console.Write("What card value do you want to ask for? ");
            List<Values> handValues = gameController.HumanPlayer.Hand.Select(card => card.Value).ToList();
            while (true)
            {
                if ((Enum.TryParse(typeof(Values), Console.ReadLine(), out var value)) && (handValues.Contains((Values)value))) return (Values)value;
                else Console.Write("Please enter a value in your hand starting with a capital letter: ");
            }
        }

        /// <summary>
        /// Prompt the human player for an opponent to ask for a card
        /// </summary>
        /// <returns>The opponent to ask</returns>
        private static Player PromptForAnOpponent()
        {
            for (int i = 0; i < gameController.Opponents.Count(); i++) Console.WriteLine($"{i + 1}. {gameController.Opponents.ToList()[i]}");
            Console.Write("Who do you want to ask for a card? ");
            while (true)
            {
                if ((int.TryParse(Console.ReadKey().KeyChar.ToString(), out int opponentIndex)) && (opponentIndex > 0) && (opponentIndex < gameController.Opponents.Count() + 1))
                    return gameController.Opponents.ToList()[opponentIndex - 1];
                else Console.Write(Environment.NewLine + "Please enter a valid number of opponent player: ");
            }
        }
    }
}
