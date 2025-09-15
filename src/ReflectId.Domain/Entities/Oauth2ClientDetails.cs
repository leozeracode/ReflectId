namespace ReflectId.Domain.Entities
{
    public class Oauth2ClientDetails : Entity
    {
        public int AccessTokenValidity { get; set; }
        public string Authorities { get; set; } = default!;
        public string ClientId { get; set; } = default!;
        public string ClientSecret { get; set; } = default!;
        public string GrantTypes { get; set; } = default!;
        public string RedirectUris { get; set; } = default!;
        public int RefreshTokenValidity { get; set; }
        public string Resources { get; set; } = default!;
        public string Scopes { get; set; } = default!;
        public bool SecretRequired { get; set; }
    }
}
