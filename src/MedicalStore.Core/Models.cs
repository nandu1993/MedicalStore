namespace MedicalStore.Core;

public enum ProductKind { Medicine, Chemical }
public record Product(long Id, string Name, ProductKind Kind, string GenericName, string Company,
    string Rack, string Unit, decimal PurchaseRate, decimal SaleRate, decimal Stock, decimal ReorderLevel,
    string Batch, DateOnly? Expiry);
public record Supplier(long Id, string Name, string Company, string Email, string Phone, string Address);
public record Rack(long Id, string Name, string Description);
public record InvoiceLine(long ProductId, decimal Quantity, decimal Rate);
public record InvoiceRequest(bool IsPurchase, string Party, DateOnly Date, decimal Discount,
    decimal Tax, decimal Paid, string Remark, IReadOnlyList<InvoiceLine> Lines);
public record InvoiceResult(long Id, string Number, decimal Total);

public record SalesSummary(string Period, int Invoices, decimal SalesBeforeTax, decimal Tax, decimal Cost, decimal GrossProfit, decimal Paid);

public static class Money
{
    public static long ToMinor(decimal value) => checked((long)decimal.Round(value * 100m, 0, MidpointRounding.AwayFromZero));
    public static decimal FromMinor(long value) => value / 100m;
    public static long ToUnits(decimal value)
    {
        if (value < 0 || decimal.Round(value, 3) != value) throw new ArgumentException("Quantity must be nonnegative, with at most 3 decimal places.");
        return checked((long)(value * 1000m));
    }
}
