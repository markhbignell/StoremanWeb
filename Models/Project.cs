namespace Storeman.Models
{
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal CurrentCost { get; set; }

        public int CustomerId { get; set; }

        public Contact? Customer { get; set; }

        // User who owns the project
        public string OwnerUserId { get; set; } = string.Empty;
        public string ProjectNumber { get; set; } = string.Empty;

        public ICollection<SystemNode> Systems { get; set; }
            = new List<SystemNode>();
    }
}
