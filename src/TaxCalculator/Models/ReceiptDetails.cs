namespace TaxCalculator.Models;
public record ReceiptDetails(
    IReadOnlyList<ReceiptItem> ReceiptItems, 
    decimal SalesTax, 
    decimal Total);
