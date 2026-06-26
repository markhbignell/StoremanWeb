namespace Storeman.Models
{
    public class SystemNode
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int ProjectId { get; set; }

        public Project? Project { get; set; }

        // Null means top-level system
        public int? ParentId { get; set; }

        public SystemNode? Parent { get; set; }

        public ICollection<SystemNode> Children { get; set; }
            = new List<SystemNode>();

        public ICollection<Component> Components { get; set; }
            = new List<Component>();
        public ICollection<SystemNodeComponent> SystemNodeComponents { get; set; }
    = new List<SystemNodeComponent>();
    }
}
