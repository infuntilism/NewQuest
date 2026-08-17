using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Магазин_на_классах;
using System.Text.Json;
using System.IO;
using System.Windows;
using System.Collections.ObjectModel;
public class MainItem
{

    public string FileItem = "FileJson.Json";
    public List<Item> BuyedItem = new List<Item>();

    public ObservableCollection<Item> items = new ObservableCollection<Item>();
    public void SaveItem()
    {
        string json = JsonSerializer.Serialize(items, new JsonSerializerOptions
        {
            WriteIndented = true,
        });
     File.WriteAllText(FileItem, json);
    }
    public void AddItems(string Name,decimal Price)
    {
        items.Add(new Item 
        {
            name = Name,
            id = items.Count+1,
            price = Price
        });
        SaveItem();
    }
    public void LoadItem()
    {
        if (File.Exists(FileItem))
        {
            string json = File.ReadAllText(FileItem);
            items = JsonSerializer.Deserialize<ObservableCollection<Item>>(json);
        }
    }
    public void BuyItem(decimal selectedItem,int selectedItemId, string selectedItemName, decimal selectedItemPrice)
    {
        MainUser user = new MainUser();

        decimal UserBalance = user.users[0].Balance;

        decimal price = selectedItem;

        decimal total = UserBalance - price;
        //MessageBox.Show(total.ToString());
        BuyedItem.Add(new Item
         {
             id = selectedItemId,
             name = selectedItemName,
             price = selectedItemPrice,
         });

    }
    public void LoadBuyItem(string FileBuyItem)
    {
        if (File.Exists(FileBuyItem))
        {
            string json = File.ReadAllText(FileBuyItem);
            BuyedItem = JsonSerializer.Deserialize<List<Item>>(json);
        }
    }


}