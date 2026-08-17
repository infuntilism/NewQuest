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

namespace Магазин_на_классах
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        MainUser user = new MainUser();
        MainItem item = new MainItem();

        public AdminWindow()
        {
            InitializeComponent();
            item.LoadItem();
            user.LoadUser();
            DataGridShop.ItemsSource = item.items;
            DataGridUser.ItemsSource = user.users;
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {

            string Name = UserName.Text;
            string Password = UserPass.Text;
            string Admin = IsAdmin.Text;
            decimal Balance = Convert.ToDecimal(BalanceTx.Text);
            bool Admins;
                



            if (Admin == "Админ")
            { Admins = true;}
            else 
            {Admins = false;}
            user.AddUser(Name, Password, Admins,Balance);

            DataGridUser.ItemsSource = null;
            DataGridUser.ItemsSource = user.users;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            string Name = ItemName.Text;
            decimal Price = Convert.ToDecimal(ItemPrice.Text);

            item.AddItems(Name,Price);

            DataGridShop.ItemsSource = null;
            DataGridShop.ItemsSource = item.items;

        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            Close();
        }
    }
}
