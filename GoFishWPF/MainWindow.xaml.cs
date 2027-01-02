using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Windows;
using GoFish;

namespace GoFishWPF
{
    public partial class MainWindow : Window
    {
        private GameController gameController;

        public MainWindow()
        {
            gameController = new GameController("Human", new List<string>() { "Computer #1" }, true);
            InitializeComponent();
        }

        private void SetCurrentMistakeMessage(string mistakeMessage) => mistakeMessageTextBlock.Text = "Current mistake message: " + mistakeMessage;

        private void newGameButton_Click(object sender, RoutedEventArgs e)
        {
            if (!gameController.GameOver) SetCurrentMistakeMessage("The game isn't over yet.");
            else if ((nameTextBox.Text == null) || (nameTextBox.Text == "")) SetCurrentMistakeMessage("You didn't enter your name.");
            else if ((numberOfOpponentsComboBox.Text == null) || (numberOfOpponentsComboBox.Text == "")) SetCurrentMistakeMessage("You didn't choose a number of opponents.");
            else
            {
                List<string> opponentsNames = new List<string>();
                if (int.TryParse(numberOfOpponentsComboBox.Text, out int numberOfOpponents))
                {
                    for (int i = 1; i < numberOfOpponents + 1; i++) opponentsNames.Add("Computer #" + i);
                }
                gameController = new GameController(nameTextBox.Text, opponentsNames, false);
                gameProgressTextBox.Text = gameController.Status;
                booksHistoryTextBox.Text = "";
                playerHandListBox.Items.Clear();
                foreach (Card card in gameController.HumanPlayer.Hand.OrderBy(card => card.Value)) playerHandListBox.Items.Add(card.ToString());
                opponentsListBox.Items.Clear();
                foreach (Player opponent in gameController.Opponents) opponentsListBox.Items.Add(opponent.Name);
            }
        }

        private void playRoundButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameController.GameOver) SetCurrentMistakeMessage("The new game hasn't started yet.");
            else if (playerHandListBox.SelectedItem == null) SetCurrentMistakeMessage("You didn't choose a value from your hand to ask for.");
            else if (opponentsListBox.SelectedItem == null) SetCurrentMistakeMessage("You didn't choose an opponent to ask.");
            else
            {
                string choosedValueFromHand = playerHandListBox.SelectedItem.ToString().Split(' ').First();
                if (Enum.TryParse(typeof(Values), choosedValueFromHand, out var valueFromHand))
                {
                    Player choosedOpponent = gameController.Opponents.Where(opponent => opponent.Name == opponentsListBox.SelectedItem.ToString()).First();
                    gameController.NextRound(choosedOpponent, (Values)valueFromHand);
                    gameProgressTextBox.Text = gameController.Status;
                    playerHandListBox.Items.Clear();
                    foreach (Card card in gameController.HumanPlayer.Hand.OrderBy(card => card.Value)) playerHandListBox.Items.Add(card.ToString());
                    booksHistoryTextBox.Text = gameController.BooksHistory;
                }
            }
        }
    }
}
