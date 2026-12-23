using GuessTheNumber.ClassFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GuessTheNumber.WindowFolder
{
    /// <summary>
    /// Логика взаимодействия для NumberGuesser.xaml
    /// </summary>
    public partial class NumberGuesser : Window
    {
        private GameLogic game;
        public NumberGuesser()
        {
            InitializeComponent();
            DifficultCB.Items.Add("Легкий 1-10");
            DifficultCB.Items.Add("Средний 1-50");
            DifficultCB.Items.Add("Сложный 1-100");
            DifficultCB.SelectedIndex = 0;
           
        }
        public  void StartGame()
        {
            int max = DifficultCB.SelectedIndex == 0 ? 10 :
                      DifficultCB.SelectedIndex == 1 ? 50 : 100;
            Random random = new Random();
            game = new GameLogic(max, random.Next(1, max + 1));
            HintLBL.Content = $"Угадайте число от 1 до {max}";
            AttemptLBL.Content = "Попыток: 0";
            GuessTB.Clear();
            GuessBTN.IsEnabled = true;


        }
        private void StartGameBTN_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }

        private void GuessBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(GuessTB.Text, out int number))
            {
                HintLBL.Content = $"Введите корректное число!";
            }
            string result = game.Guess(number);
            AttemptLBL.Content = $"Попыток: {game.Attempts}";
            switch (result)
            {
                case "Correct": HintLBL.Content = "Поздравляю! Вы угадали!";
                    GuessBTN.IsEnabled = false;
                    break;
                case "Higher": HintLBL.Content = "Загаданное число больше!";
                    break;
                case "Lower": HintLBL.Content = "Загаданное число меньше!";
                    break;
                case "Invalid": HintLBL.Content = $"Введите число от 1 до {game.MaxNumber}";
                    break;
            }
        }
    }
}
