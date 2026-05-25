using System;

public struct Product
{
    public int Id;
    public string Name;         // Наименование
    public string Unit;         // Единица измерения
    public double Price;        // Цена
    public int Quantity;        // Количество
    public int SupplierId;      // Код поставщика

    public void PrintRow()
    {
        Console.WriteLine($"| {Id,-4} | {Name,-20} | {Unit,-5} | {Price,8:F2} | {Quantity,6} | {SupplierId,4} |");
    }
}