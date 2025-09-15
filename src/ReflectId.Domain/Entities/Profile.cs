using System.ComponentModel.DataAnnotations.Schema;

namespace ReflectId.Domain.Entities
{
    public class Profile : Entity
    {
        protected Profile() { }
        public Guid? AccountId { get; set; }  
        public Guid ProductServiceId { get; set; }
        public string Name { get; set; } = default!;

        [ForeignKey(nameof(AccountId))]
        public Account? Account { get; set; }

        [ForeignKey(nameof(ProductServiceId))]
        public ProductService ProductService { get; set; } = default!;

        public ICollection<UserAccountProfile> UserAccountProfiles { get; set; } = new List<UserAccountProfile>();

        // M:N 
        public ICollection<Feature> Features { get; set; } = new List<Feature>();

    }
}
