using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using GoFish;

namespace GoFishWPF
{
    public class GameState
    {
        public readonly IEnumerable<Player> Players;
        public readonly IEnumerable<Player> Opponents;
        public readonly Player HumanPlayer;
        public bool GameOver { get; set; } = false;
        public string BooksHistory = "";
        public readonly Deck Stock;

        /// <summary>
        /// Constructor creates the players and deals their first hands
        /// </summary>
        /// <param name="humanPlayerName">Name of the human player</param>
        /// <param name="opponentNames">Names of the computer players</param>
        /// <param name="stock">Shuffled stock of cards to deal from</param>
        public GameState(string humanPlayerName, IEnumerable<string> opponentNames, Deck stock)
        {
            this.Stock = stock;
            HumanPlayer = new Player(humanPlayerName);
            List<Player> opponents = new List<Player>();
            foreach (string opponentName in opponentNames)
            {
                opponents.Add(new Player(opponentName));
            }
            Opponents = opponents;
            Players = new List<Player>() { HumanPlayer }.Concat(Opponents);
            foreach (Player player in Players)
            {
                player.GetNextHand(Stock);
            }
        }

        /// <summary>
        /// Gets a random player that doesn't match the current player
        /// </summary>
        /// <param name="currentPlayer">The current player</param>
        /// <returns>A random player that the current player can ask for a card</returns>
        public Player RandomPlayer(Player currentPlayer) => Players.Where(player => player != currentPlayer).Skip(Player.Random.Next(Players.Count() - 1)).First();

        /// <summary>
        /// Makes one player play a round
        /// </summary>
        /// <param name="player">The player asking for a card</param>
        /// <param name="playerToAsk">The player being asked for a card</param>
        /// <param name="valueToAskFor">The value to ask the player for</param>
        /// <param name="stock">The stock to draw cards from</param>
        /// <returns>A message that describes what just happened</returns>
        public string PlayRound(Player player, Player playerToAsk, Values valueToAskFor, Deck stock)
        {
            string message = (((int)valueToAskFor > 1) && ((int)valueToAskFor < 11)) ? 
                $"{player.Name} asked {playerToAsk.Name} for {(int)valueToAskFor}{Environment.NewLine}" :
                $"{player.Name} asked {playerToAsk.Name} for {valueToAskFor}s{Environment.NewLine}";
            IEnumerable<Card> cards = playerToAsk.DoYouHaveAny(valueToAskFor, stock);
            if (cards.Count() > 0)
            {
                IEnumerable<Values> booksBeforeAddingCards = player.Books.ToList();
                player.AddCardsAndPullOutBooks(cards);
                AddBooksToHistory(player.Name, booksBeforeAddingCards, player.Books);
                if (((int)valueToAskFor > 1) && ((int)valueToAskFor < 11)) 
                    message += $"{playerToAsk.Name} has {cards.Count()} '{(int)valueToAskFor}' card{Player.S(cards.Count())}";
                else message += $"{playerToAsk.Name} has {cards.Count()} {valueToAskFor} card{Player.S(cards.Count())}";
            }
            else if (stock.Count() == 0)
            {
                message += "The stock is out of cards";
            }
            else
            {
                IEnumerable<Values> booksBeforeAddingCards = player.Books.ToList();
                player.DrawCard(stock);
                AddBooksToHistory(player.Name, booksBeforeAddingCards, player.Books);
                message += player.Name + " drew a card";
            }
            if (player.Hand.Count() == 0)
            {
                player.GetNextHand(stock);
                message += $"{Environment.NewLine}{player.Name} ran out of cards, drew {player.Hand.Count()} from the stock";
            }
            return message;
        }

        /// <summary>
        /// Checks for a winner by seeing if any players have any cards left, sets GameOver if the game is over and there's a winner
        /// </summary>
        /// <returns>A string with the winners, an empty string if there are no winners</returns>
        public string CheckForWinner()
        {
            IEnumerable<Player> playersWithoutCards = Players.Where(player => player.Hand.Count() == 0);
            if (playersWithoutCards.Count() < Players.Count()) return "";
            GameOver = true;
            int maxBooksCount = Players.Select(player => player.Books.Count()).Max();
            List<Player> winners = Players.Where(player => player.Books.Count() == maxBooksCount).ToList();
            if (winners.Count() == 1) return "The winner is " + winners.First().Name;
            string message = "The winners are " + winners.First().Name;
            for (int i = 1; i < winners.Count(); i++)
            {
                message += " and " + winners[i].Name;
            }
            return message;
        }

        /// <summary>
        /// Adds a message to the history that the player has collected new books
        /// </summary>
        /// <param name="playerAddedBooksName">A player who has collected new books</param>
        /// <param name="booksBeforeAddingCards">Player's books before he took the cards</param>
        /// <param name="booksAfterAddingCards">Player's books after he has taken cards</param>
        private void AddBooksToHistory(string playerAddedBooksName, IEnumerable<Values> booksBeforeAddingCards, IEnumerable<Values> booksAfterAddingCards)
        {
            IEnumerable<Values> addedBooks = booksAfterAddingCards.Except<Values>(booksBeforeAddingCards);
            foreach (Values bookValue in addedBooks)
            {
                string message = (((int)bookValue > 1) && ((int)bookValue < 11)) ?
                    $"{playerAddedBooksName} collected a book of {(int)bookValue}" :
                    $"{playerAddedBooksName} collected a book of {bookValue}s";
                BooksHistory += message + Environment.NewLine;
            }
        }
    }
}
