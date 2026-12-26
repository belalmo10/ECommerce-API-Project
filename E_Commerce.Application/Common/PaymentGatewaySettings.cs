namespace E_Commerce.Application.Common
{
    public class PaymentGatewaySettings
    {
        public string SecretKey { get; set; } = default!;
        public string DefaultCurrency { get; set; } = default!;
        public string webhookSecret { get; set; }
    }
}
