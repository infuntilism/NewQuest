using System;
using System.Collections.Generic;
using System.Text;

public class User
{
    public int UserID { get; set; }
    public string UserLogin {  get; set; }
    public string Password { get; set; }
    public decimal Balance { get; set; }
    public bool IsAdmin { get; set; }
}
