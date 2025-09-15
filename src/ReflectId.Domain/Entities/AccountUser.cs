using System.ComponentModel.DataAnnotations.Schema;

namespace ReflectId.Domain.Entities
{
    public class AccountUser : Entity
    {
        protected AccountUser() { }

        public Guid AccountId { get; set; }
        public Guid UserId { get; set; }
        public bool IsAdmin { get; set; }

        [ForeignKey(nameof(AccountId))]
        public Account Account { get; set; } = default!;

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = default!;
    }
}
