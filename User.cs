using System;

namespace lesson_7hometask;

public class User
{
    public string FirstName;
    public string LastName;
    public string UserName;
    public string Password;
    public bool IsLoggedIn;
    public void Login(string username, string password)
    {
        if (username == UserName && password == Password)
        {
            System.Console.WriteLine("User logged in successfully");
            IsLoggedIn = true;
            return;
        }
        if (username == UserName && password != Password)
        {
            System.Console.WriteLine("Your password is incorrect");
            IsLoggedIn = false;
            return;
        }
        if(username != UserName && password == Password)
        {
            System.Console.WriteLine("Your username is incorrect");
            IsLoggedIn = false;
            return;
        }
        if(username != UserName && password != Password)
        {
            System.Console.WriteLine("Your password and username is incorrect");
            IsLoggedIn = false;
            return;
        }
    }
    public void LogOut()
    {
        IsLoggedIn = false;
    }
    public string GetFullInfo()
    {
        return $"{FirstName} {LastName} - {IsLoggedIn}";
    }
}
