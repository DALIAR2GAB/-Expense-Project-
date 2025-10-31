using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace ExpenseProject
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public class person
        {
            public person()
            {
            }

            public string Firstname { get; set; }
            public string Secondname { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
            public int Phone { get; set; }
        }
    }

}
