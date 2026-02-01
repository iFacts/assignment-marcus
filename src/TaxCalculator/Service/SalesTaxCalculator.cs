using TaxCalculator.Models;

namespace TaxCalculator.Service;

public class SalesTaxCalculator
{
    public static ReceiptDetails Process(params Item[] items)
    {
        decimal totalTax = 0.0m;
        decimal totalPrice = 0.0m;
        List<ReceiptItem> receiptItems = new List<ReceiptItem>();
        foreach (var item in items)
        {
            decimal itemTax = 0.0m;
            if (item.Category == Category.General)
            {
                itemTax = item.Price * 0.15m;
            }
            if (item.IsImported)
            {
                itemTax += item.Price * 0.1m;
            }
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
}
