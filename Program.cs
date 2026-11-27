using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

List<Product> items =
[
    new("A-100", "Кабель USB-C"),
    new("B-205", "Миша бездротова"),
    new("A-100", "Кабель USB-C"),
    new("C-310", "Клавіатура"),
    new("D-415", "Монітор 24 дюйми"),
    new("B-205", "Миша бездротова"),
    new("E-520", "Навушники"),
    new("F-630", "Вебкамера")
];

HashSet<Product> unique = [.. items];

Dictionary<Product, int> stock = new()
{
    [new("A-100", "Кабель USB-C")] = 17
};
stock[new("A-100", "Кабель USB-C")] = 25;

Product a = new("A-100", "Кабель USB-C");
Product b = new("A-100", "Кабель USB-C");

Console.WriteLine(a.Equals(b));
Console.WriteLine(unique.Count);
Console.WriteLine(unique.Contains(a));
Console.WriteLine(stock.Count);
Console.WriteLine(stock.ContainsKey(a));

class Product(string code, string name)
{
    public string Code { get; } = code;
    public string Name { get; set; } = name;

    public override bool Equals(object? obj)
    {
        return obj is Product other && Code == other.Code;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Code);
    }
}
