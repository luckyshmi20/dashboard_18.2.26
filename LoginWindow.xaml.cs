using StudentDashboard.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StudentDashboard
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;
            var userId = DatabaseHandler.ValidateUser(UsernameBox.Text, PasswordBox.Password);

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password to proceed"); 
            }
            else if(userId == 0)
            {
                MessageBox.Show("Invalid username or password");
            }
            else
            {
                CurrentUser.CurrentUserID = userId;
                new MainWindow().Show();
                this.Close();
            }

        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow().Show();
            this.Close();
        }
    }
}
