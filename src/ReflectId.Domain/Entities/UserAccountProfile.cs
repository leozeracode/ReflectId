using System.ComponentModel.DataAnnotations.Schema;

namespace ReflectId.Domain.Entities
{
    public class UserAccountProfile : Entity
    {
        protected UserAccountProfile() { }
        public Guid? AccountId { get; set; }
        public Guid ProfileId { get; set; }
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = default!;

        [ForeignKey(nameof(ProfileId))]
        public Profile Profile { get; set; } = default!;

        [ForeignKey(nameof(AccountId))]
        public Account? Account { get; set; }
    }
}
