using System;
using System.Windows;
using System.Windows.Media;

namespace GuessNumber
{
    public partial class MainWindow : Window
    {
        Random random = new Random();
        int secretNumber;
        int attempts;

        public MainWindow()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            secretNumber = random.Next(1, 101);
            attempts = 0;

            txtHint.Text = "";
            txtAttempts.Text = "Колво пыток 0";
            txtNumber.Clear();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            int userNumber;

            if (!int.TryParse(txtNumber.Text, out userNumber))
            {
                MessageBox.Show("ВВеди число подозреваемого");
                return;
            }

            attempts++;
            txtAttempts.Text = $"Колво пыток: {attempts}";

            if (userNumber < secretNumber)
            {
                txtHint.Text = "Казнили не того - Больше";
                txtHint.Foreground = Brushes.Red;
            }
            else if (userNumber > secretNumber)
            {
                txtHint.Text = "Казнили не того - Меньше";
                txtHint.Foreground = Brushes.Green;
            }
            else
            {
                txtHint.Text = "Вы угадали";
                txtHint.Foreground = Brushes.Purple;

                MessageBox.Show($" угадали вора за {attempts} пыток");
            }

            txtNumber.Clear();
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }
    }
}




