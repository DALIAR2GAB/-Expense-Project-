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
using System.Windows.Navigation;
using System.Windows.Shapes;
using static ExpenseProject.App;

namespace ExpenseProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : NavigationWindow
    {
        person person = new person
        {
            Firstname = "Dalia",
            Secondname = "Ragab",
            Address = "Cairo, Egypt",
            Email = "dalia@gmail.com",
            Phone = 1234567890,
        };
        public MainWindow()
        {
            InitializeComponent();

            this.DataContext = person;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"{person.Firstname}");

        }

    }
}
