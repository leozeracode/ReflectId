namespace ReflectId.Domain.Entities
{
    public class AccessCode : Entity
    {
        public Guid UserId { get; set; }
        public string Code { get; set; } = default!;
        public string Type { get; set; } = default!;
        public DateTime ValidAt { get; set; }

        public User User { get; set; } = default!;
    }
}
