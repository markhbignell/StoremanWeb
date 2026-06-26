namespace Storeman.Models
{
    public class Component
    {
        public int Id { get; set; }
        public string PartNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DatasheetPath { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public Contact? Supplier { get; set; }
        public int LeadTimeWeeks { get; set; }
        public decimal Cost { get; set; }
        public bool OnOrder { get; set; }
        public bool Received { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateTime? OrderDate { get; set; }
        public DateTime? ExpectedDate { get; set; }        
        public string EngineeringPartNumber { get; set; } = string.Empty;       
        public string Manufacturer { get; set; } = string.Empty;
        public string ManufacturerPartNumber { get; set; } = string.Empty;
        public string SupplierPartNumber { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public ICollection<SystemNodeComponent> SystemNodeComponents { get; set; }
    = new List<SystemNodeComponent>();
        public string ProductSpecPath { get; set; } = string.Empty;

        public string CadFilePath { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
    }
}
