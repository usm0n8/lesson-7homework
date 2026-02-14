using System;

namespace lesson_7hometask;

public class Author
{
    string name;
    int age;
    string nationality;
    public Author(){return;}
    public Author(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            System.Console.WriteLine("Add your name please!");
            return;
        }
        if(age == 0)
        {
            System.Console.WriteLine("Add your age please!");
            return;
        }
        this.name = name;
        this.age = age;
    }
    public Author(string name, int age, string nation)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            System.Console.WriteLine("Add your name please!");
            return;
        }
        if(age == 0)
        {
            System.Console.WriteLine("Add your age please!");
            return;
        }
        if (string.IsNullOrWhiteSpace(nation))
        {
            System.Console.WriteLine("Add your nation please!");
            return;
        }
        this.name = name;
        this.age = age;
        nationality = nation;
    }
    public string GetName()
    {
        return name;
    }
    public int GetAge()
    {
        return age;
    }
    public string GetNationality()
    {
        return nationality;
    }
    public void Introduce()
    {
        System.Console.WriteLine($"Номи ман {name}. Ман {age} сола ҳастам. Ман аз {nationality} ҳастам.");
    }
    public void CelebrateBirthday()
    {
        age++;
    }
}
