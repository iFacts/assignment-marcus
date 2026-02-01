namespace TaxCalculator.Models;
public record Item
{
    public string Name { get; }
    public decimal Price { get; }
    public Category Category { get; }
    public bool IsImported { get; }
    
    public Item(string name, decimal price)
        : this(name, price, Category.General, false)
    {
    }

    public Item(string name, decimal price, Category category)
        : this(name, price, category, false)
    {
    }

    public Item(string name, decimal price, bool isImported)
        : this(name, price, Category.General, isImported)
    {
    }

    public Item(string name, decimal price, Category category, bool isImported)
    {
        Name = name;
        Price = price;
        Category = category;
        IsImported = isImported;
    }
}