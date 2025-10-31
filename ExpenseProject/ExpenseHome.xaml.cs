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

namespace Epenseproject
{
    /// <summary>
    /// Interaction logic for ExpenseHome.xaml
    /// </summary>
    public partial class ExpenseHome : Page
    {
        public ExpenseHome()
        {
            InitializeComponent();
        }

        private void buttonclick(object sender, RoutedEventArgs e)
        {
            ExpenseReportpage expenseReportpage=new ExpenseReportpage(this.listbox.SelectedItem.ToString());
            this.NavigationService.Navigate(expenseReportpage);
        }
    }
}
