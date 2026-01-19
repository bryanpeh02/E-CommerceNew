using Microsoft.Identity.Client;

namespace E_Commerce.Models
{
    public class StripeSecrets
    {
        public string? SecretKey { get; set; }
        public string? PublishableKey { get; set; }
    }
}
