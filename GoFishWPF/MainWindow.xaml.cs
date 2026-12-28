using System;
using System.Collections.Generic;
using System.Text;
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
    }
}
