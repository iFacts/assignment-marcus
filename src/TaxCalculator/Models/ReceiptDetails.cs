namespace TaxCalculator.Models;
public record ReceiptDetails(
    List<ReceiptItem> ReceiptItems, 
    decimal SalesTax, 
    decimal Total);
