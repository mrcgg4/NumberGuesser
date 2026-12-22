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
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void LoginBTN_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTB.Text))
            {
                MessageBox.Show("Ошибка","Введите логин",MessageBoxButton.OK,MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(PasswordPB.Password))
            {
                MessageBox.Show("Ошибка", "Введите пароль", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            if (Auth.Check(LoginTB.Text,PasswordPB.Password.ToString()))
            {
                NumberGuesser numberGuesser = new NumberGuesser();
                numberGuesser.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка", "Неверный логин или пароль", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
    }
}
