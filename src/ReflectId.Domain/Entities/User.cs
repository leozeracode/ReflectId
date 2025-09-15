namespace ReflectId.Domain.Entities
{
    public class User : Entity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Password { get; set; } = default!;

        public string TaxId { get; set; } = default!;        
        public string ExternalId { get; set; } = default!;     
        public string Login { get; set; } = default!;
        public string WhatsPhone { get; set; } = default!;     
        public string UserLanguage { get; set; } = default!;   
        public string Token { get; set; } = default!;
        public bool FirstAccess { get; set; }                  
        public bool IsActive { get; set; }                     
        public DateTime LastAccess { get; set; }  

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<AccountUser> AccountUsers { get; set; } = new List<AccountUser>();
        public ICollection<UserAccountProfile> UserAccountProfiles { get; set; } = new List<UserAccountProfile>();
        public ICollection<AccessCode> AccessCodes { get; set; } = new List<AccessCode>();

        // M:N
        public ICollection<ProductService> ProductServices { get; set; } = new List<ProductService>();
    }
}
}
