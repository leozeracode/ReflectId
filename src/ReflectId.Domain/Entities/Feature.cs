namespace ReflectId.Domain.Entities
{
    public class Feature : Entity
    {
        public Guid ProductServiceId { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;

        public ProductService ProductService { get; set; } = default!;
        public ICollection<Profile> Profiles { get; set; } = new List<Profile>();
    }
}
