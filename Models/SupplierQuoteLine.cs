namespace Storeman.Models;

public class SupplierQuoteLine
{
    public int Id { get; set; }

    public int SupplierQuoteId { get; set; }
    public SupplierQuote? SupplierQuote { get; set; }

    public int SystemNodeComponentId { get; set; }
    public SystemNodeComponent? SystemNodeComponent { get; set; }

    public int QuantityQuoted { get; set; }

    public decimal UnitCost { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }

    public bool Accepted { get; set; }
}