namespace NameListClient.Models
{
    public class Name
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }

        public Name(Name? other = null)
            {
                if (other != null)
                {
                    Id = other.Id;
                    FirstName = other.FirstName;
                    LastName = other.LastName;
                    Email = other.Email;
                    CreatedAt = other.CreatedAt;
                }
            }
    }
    
}
