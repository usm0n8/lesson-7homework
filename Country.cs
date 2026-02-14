using System;

namespace lesson_7hometask;

public class Country
{
    string name;
    string capital;
    int population;
    string officialLanguage;
    public Country(string name, string capital, int population, string officiallang)
    {
        this.name = name;
        this.capital = capital;
        this.population = population;
        officialLanguage = officiallang;
    }
    public void SetCapital(string newcapital)
    {
        capital = newcapital;
    }
    public string GetCapital()
    {
        return capital;
    }
    public void SetPopulation(int newpopul)
    {
        population = newpopul;
    }
    public int GetPopulation()
    {
        return population;
    }
    public void SetOfficialLanguage(string newlang)
    {
        officialLanguage = newlang;
    }
    public string GetOfficialLanguage()
    {
        return officialLanguage;
    }
}
