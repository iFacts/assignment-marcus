namespace TaxCalculator.Models;
public record Item(
    string Name, 
    decimal Price, 
    Category Category = Category.General);