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
    // <summary>
    // Interaction logic for RegisterWindow.xaml
    // </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (usernameBox.Text == "" || passwordBox.Password == "")
            {
                MessageBox.Show("Please ensure all fields are filled before trying to register!");
            } 
            else if(passwordBox.Password.Length <=8)
            {
                MessageBox.Show("Password must be longer than 8 characters for safety!");
            }
            else
            {
                DatabaseHandler.AddUser(usernameBox.Text, passwordBox.Password);
                MessageBox.Show("Registration Successful! Please login with your new credentials.");
            }
        }

        private void ReturnLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow log = new LoginWindow();
            log.Show();
            this.Close();
        }
    }
}
