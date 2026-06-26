namespace Storeman.Models
{
    public class Contact
    {
        public int Id { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public bool IsCustomer { get; set; }

        public bool IsSupplier { get; set; }

        public ICollection<ContactPerson> ContactPeople { get; set; }
            = new List<ContactPerson>();
    }
}
