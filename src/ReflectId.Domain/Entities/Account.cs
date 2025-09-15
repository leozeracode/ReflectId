using System.ComponentModel.DataAnnotations.Schema;

namespace ReflectId.Domain.Entities
{
    public class Account : Entity
    {
        protected Account() { }
        public Guid UserOwnerId { get; set; }
        public Guid ProductServiceId { get; set; }
        public string ContractCode { get; set; } = default!;
        public string OwnerTaxId { get; set; } = default!;
        public string ContractCompany { get; set; } = default!;
        public string ContractBranch { get; set; } = default!;
        public string ProductName { get; set; } = default!;
        public bool IsActive { get; set; }

        //  (1:N)
        public ICollection<Profile> Profiles { get; set; } = new List<Profile>();
        public ICollection<AccountUser> AccountUsers { get; set; } = new List<AccountUser>();
        public ICollection<UserAccountProfile> UserAccountProfiles { get; set; } = new List<UserAccountProfile>();

        // (N:1)
        [ForeignKey(nameof(ProductServiceId))]
        public ProductService ProductService { get; set; } = default!;

        [ForeignKey(nameof(UserOwnerId))]
        public User UserOwner { get; set; } = default!;
    }
}
