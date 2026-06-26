namespace Storeman.Models
{
    public class ContactPerson
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Telephone { get; set; } = string.Empty;

        public int ContactId { get; set; }

        public Contact? Contact { get; set; }
    }
}
