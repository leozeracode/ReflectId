namespace ReflectId.Domain.Entities
{
    public class ProductService : Entity
    {
        public Guid? OwnerProductId { get; set; }

        public string Description { get; set; } = default!;
        public string Name { get; set; } = default!;

        //  (1:N)
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<Profile> Profiles { get; set; } = new List<Profile>();
        public ICollection<Feature> Features { get; set; } = new List<Feature>();

        // (N:1 parent / 1:N children)
        public ProductService? Parent { get; set; }
        public ICollection<ProductService> Children { get; set; } = new List<ProductService>();

        // M:N with User
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
