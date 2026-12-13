using System;

public class Venue
{
    private string _name;
    private string _city;
    private int _capacity;

    public Venue(string name, string city, int capacity)
    {
        _name = name;
        _city = city;
        _capacity = capacity;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetCity()
    {
        return _city;
    }

    public string GetDisplayText()
    {
        return $"{_name}, {_city} (capacity {_capacity})";
    }

    public string GetSaveString()
    {
        return $"{_name}|{_city}|{_capacity}";
    }
}
