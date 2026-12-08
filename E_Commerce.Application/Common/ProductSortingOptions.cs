using System.Text.Json.Serialization;

namespace E_Commerce.Application.Common
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProductSortingOptions
    {
        NameAsc = 1,
        NameDesc = 2,
        PriceAsc = 3,
        PriceDesc = 4,
    }
}
