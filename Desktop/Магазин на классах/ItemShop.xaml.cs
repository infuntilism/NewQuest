using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static MainUser;

namespace Магазин_на_классах
{
    public partial class ItemShop : Window
    {
        public string FileBuyItem = "BuyItem.Json";
        MainUser user = new MainUser();
        MainItem item = new MainItem();

        public ItemShop()
        {
            user.LoadUser();
            InitializeComponent();
            MainItem item = new MainItem();
            item.LoadItem();

            DataGridShop.ItemsSource = item.items;

        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            Close();
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            decimal UserBalance = CurrentUser.User.Balance; 
            Item selectedItem = DataGridShop.SelectedItem as Item;

            if (selectedItem == null)
            {
                MessageBox.Show("Выберите предмет.");
                return;
            }

            decimal price = selectedItem.price;
            CurrentUser.User.Balance -= selectedItem.price;
            user.SaveUser();
            MessageBox.Show(CurrentUser.User.Balance.ToString());
            BalanceTx.Text = CurrentUser.User.Balance.ToString();

            //item.BuyItem(price);
            item.BuyItem(price,selectedItem.id,selectedItem.name,selectedItem.price);
            string json = JsonSerializer.Serialize(item.BuyedItem, new JsonSerializerOptions
            {
                WriteIndented = true,
            });


            File.WriteAllText(FileBuyItem, json);

            user.SaveUser();
            item.LoadBuyItem(FileBuyItem);
            DataGridBuyItem.ItemsSource = item.BuyedItem;
        }

        private void Return(object sender, RoutedEventArgs e)
        {   
            Item selectedItem = DataGridBuyItem.SelectedItem as Item;
            //item.BuyItem(selectedItem.price);
            DataGridBuyItem.ItemsSource = null;
            DataGridBuyItem.ItemsSource = user.users;


        }

    }
}
