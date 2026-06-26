namespace Storeman.Models;

public class SystemNodeComponent
{
    public int Id { get; set; }
    public int SystemNodeId { get; set; }
    public SystemNode? SystemNode { get; set; }
    public int ComponentId { get; set; }
    public Component? Component { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal CostAtUse { get; set; }
    public DateTime? QuoteRequestedDate { get; set; }
    public string QuoteRequestedBy { get; set; } = string.Empty;
    public DateTime? QuoteReceivedDate { get; set; }
    public string QuoteDocumentPath { get; set; } = string.Empty;
    public bool Ordered { get; set; }
    public DateTime? OrderDate { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
}