using System;

public struct Supplier
{
    public int Id;
    public string CompanyName;  // Название компании
    public string Address;      // Адрес

    public void PrintRow()
    {
        Console.WriteLine($"| {Id,-4} | {CompanyName,-25} | {Address,-30} |");
    }
}