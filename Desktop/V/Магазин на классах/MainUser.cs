using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json;
using System.Windows;
using System.Xml.Linq;
using Магазин_на_классах;

public class MainUser
{
    public string FileUser = "FileUser.Json";
    public static class CurrentUser
    {
        public static User User { get; set; }
    }

    public ObservableCollection<User> users = new ObservableCollection<User>()
    {
        new User{ UserID = 1,UserLogin = "Алексей",Password = "1234",IsAdmin = true,Balance= 10000 },
        new User{ UserID = 2,UserLogin = "Владимир",Password = "4321",IsAdmin = false,Balance = 10000 },
    };

    public void SaveUser()
    {
        string json = JsonSerializer.Serialize(users, new JsonSerializerOptions
        {
            WriteIndented = true,
        });
        File.WriteAllText(FileUser, json);

    }
    public void Avtoriz(string Login, string Password)
    {
        if (!File.Exists(FileUser))
        {
            File.WriteAllText(FileUser, "[]");
        }
        string json = File.ReadAllText(FileUser);
        ObservableCollection<User> users = JsonSerializer.Deserialize<ObservableCollection<User>>(json);
        if (users == null)
        {
            MessageBox.Show("Файл Ненайден");
        }
        foreach (User user in users)
        {
            if (user.UserLogin == Login && user.Password == Password)
            {
                CurrentUser.User = user;  
                if (user.IsAdmin == true)
                {
                    AdminWindow window = new AdminWindow();
                    window.Show();
                    return;


                }
                ItemShop ShopWindow = new ItemShop();
                ShopWindow.Show();
                return;

            }

        }
        return;
    }
    public void AddUser(string  UserName, string Password , bool IsAdmin,decimal Balance)
    {
        users.Add(new User
        {
            UserID = users.Count+1,
            UserLogin = UserName,
            Password = Password,
            IsAdmin = IsAdmin,
            Balance = Balance
        });
      SaveUser();
    
    }
    public void LoadUser()
    {
        if (File.Exists(FileUser))
        {
            string json = File.ReadAllText(FileUser);
            users = JsonSerializer.Deserialize<ObservableCollection<User>>(json);
        }
    }
    public void SaveBuyItem()
    {

    }


}