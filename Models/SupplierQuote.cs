namespace Storeman.Models;

public class SupplierQuote
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public Contact? Supplier { get; set; }
    public DateTime QuoteRequestedDate { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime? QuoteReceivedDate { get; set; }
    public string QuoteReference { get; set; } = string.Empty;
    public string QuotePdfPath { get; set; } = string.Empty;
    public string Status { get; set; } = "Requested";
    // Requested, Received, Accepted, Rejected
    public string Notes { get; set; } = string.Empty;
    public ICollection<SupplierQuoteLine> Lines { get; set; }
        = new List<SupplierQuoteLine>();
    public bool PurchaseOrderRaised { get; set; }
    public DateTime? PurchaseOrderDate { get; set; }
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public string PurchaseOrderPath { get; set; } = string.Empty;
}