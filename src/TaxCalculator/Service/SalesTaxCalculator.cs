using System.Diagnostics.CodeAnalysis;
using TaxCalculator.Models;

namespace TaxCalculator.Service;

public class SalesTaxCalculator
{
    private const decimal GeneralTaxRate = 0.15m;
    private const decimal ImportTaxRate = 0.10m;

    public static ReceiptDetails Process([NotNull]params Item[] items)
    {
        if (items == null)
            throw new ArgumentNullException(nameof(items));

        decimal totalTax = 0.0m;
        decimal totalPrice = 0.0m;
        List<ReceiptItem> receiptItems = new List<ReceiptItem>();
        foreach (var item in items)
        {
            decimal itemTax = CalculateTax(item);
            totalTax += itemTax;
            totalPrice += item.Price + itemTax;

            receiptItems.Add(
                new ReceiptItem(
                    RoundUp(item.Price + itemTax)
                    ));
        }
        return new ReceiptDetails(
            receiptItems,
            RoundUp(totalTax),
            RoundUp(totalPrice));
    }

    private static decimal RoundUp(decimal amount)
    {
        return Math.Round(amount, 2);
    }

    private static decimal CalculateTax(Item item)
    {
        decimal itemTax = 0.0m;
        if (item.Category == Category.General)
        {
            itemTax += item.Price * GeneralTaxRate;
        }
        if (item.IsImported)
        {
            itemTax += item.Price * ImportTaxRate;
        }
        return itemTax;
    }
}
