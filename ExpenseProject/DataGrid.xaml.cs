using ExpenseProject;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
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
    /// Interaction logic for DataGrid.xaml
    /// </summary>
    public partial class DataGrid : Page
    {
        espenseEntities4 db=new espenseEntities4();
        public DataGrid()
        {
            InitializeComponent();
            datagrid.ItemsSource = LoadCollectionData();
            datagrid.ItemsSource = db.Expense_Report.ToList();

        }


        private List<Author> LoadCollectionData()
        {
            List<Author> authors = new List<Author>();
            authors.Add(new Author()
            {
                AuthorId = 101,
                AuthorName = "Dalia Ragab",
                Booktittle = DateTime.Now,
                IsMVP = true
            });

            authors.Add(new Author()
            {
                AuthorId = 102,
                AuthorName = "Ahmed Ali",
                Booktittle = DateTime.Now,
                IsMVP = false
            });
            authors.Add(new Author()
            {
                AuthorId = 103,
                AuthorName = "Sara Mohamed",
                Booktittle = DateTime.Now,
                IsMVP = true
            });
            return authors;

        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            if(id.Text != "")
            {
                MessageBox.Show("id gertenly outomaticly");
            }

            Expense_Report dbase = new Expense_Report();
            dbase.Names=name.Text;
            dbase.Amount=int.Parse(amount.Text);
            dbase.Department=department.Text;
            dbase.ExpenseType=type.Text;
             
            db.Expense_Report.Add(dbase);
            db.SaveChanges();

            MessageBox.Show("Data Saved Succfully");

        }

        private void update_Click(object sender, RoutedEventArgs e)
        {
            Expense_Report rec = new Expense_Report();
            int idd = int.Parse(id.Text);
            rec = db.Expense_Report.First(x => x.ID == idd);
            rec.Names = name.Text;
            rec.Department = department.Text;
            rec.ExpenseType=type.Text;
            rec.Amount =int.Parse( amount.Text);

            db.Expense_Report.AddOrUpdate(rec);
            db.SaveChanges();
              
            MessageBox.Show("updated succ");

        }

        private void refresh_Click(object sender, RoutedEventArgs e)
        {
            datagrid.ItemsSource = db.Expense_Report.ToList();
        }

        private void delte_Click(object sender, RoutedEventArgs e)
        {
            int idd= int.Parse(id.Text);
            Expense_Report rec=db.Expense_Report.First(x=>x.ID == idd);
            db.Expense_Report.Remove(rec);
            db.SaveChanges();
            MessageBox.Show("deleting succ");
        }
    }
}
