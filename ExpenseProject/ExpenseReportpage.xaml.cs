using ExpenseProject;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
    /// Interaction logic for ExpenseReportpage.xaml
    /// </summary>
    public partial class ExpenseReportpage : Page
    {

        person _person = new person();
        public ExpenseReportpage(string data)
        {
            InitializeComponent();
            var substring = data.Split(' ');
            string name = substring.Last();
            _person.Names = name;
            this.DataContext = _person;

            showthereport();
        }


        private void showbyentity()
        {
            espenseEntities4 db = new espenseEntities4();
            expensedata.ItemsSource = db.Expense_Report.Where(x => x.Names == _person.Names).ToList();

            var res = db.Expense_Report.Where(x => x.Names == _person.Names).Select(x => x.Department);

            step2.Content = res.FirstOrDefault();

        }

        public class person
        {
            public string Names { get; set; }


        }


        private void showthereport()
        {
            System.Data.SqlClient.SqlConnection conn = new SqlConnection(
              "Data Source=DESKTOP-N3RSF4L;Initial Catalog=espense;Integrated Security=True;TrustServerCertificate=True"
            );
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandText = "SELECT * FROM expense2 WHERE Names = @Names";
            cmd.Parameters.AddWithValue("@Names", _person.Names);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable db=new DataTable("expense");
            adapter.Fill(db);

            expensedata.ItemsSource = db.DefaultView;
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                step2.Content = reader["Department"].ToString();
            }

        }

        private void modify_Click(object sender, RoutedEventArgs e)
        {
            DataGrid ne=new DataGrid();
            this.NavigationService.Navigate(ne);
        }
    }
}
