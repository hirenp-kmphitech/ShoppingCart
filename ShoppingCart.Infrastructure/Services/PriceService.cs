using System.Text.Json;
using ShoppingCart.Core.Domain;
using ShoppingCart.Core.Interfaces;

namespace ShoppingCart.Infrastructure.Services
{
    /// <summary>
    /// Retrieves product prices from the external price API.
    /// Base URL: https://equalexperts.github.io/
    /// </summary>
    public class PriceService : IPriceService
    {
        private readonly HttpClient _httpClient;
        private const string BASE_URL = "https://equalexperts.github.io/";
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public PriceService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.BaseAddress = new Uri(BASE_URL);
        }

        public async Task<Product> GetProductWithPriceAsync(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty");

            var response = await _httpClient.GetAsync($"backend-take-home-test-data/{productName}.json");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var priceResponse = JsonSerializer.Deserialize<PriceResponse>(content, _jsonSerializerOptions);

            if (priceResponse == null || priceResponse.Price <= 0)
                throw new InvalidOperationException("Invalid price response from API");

            var product = new Product(productName);
            product.SetPrice(priceResponse.Price);
            return product;
        }

        private class PriceResponse
        {
            public decimal Price { get; set; }
        }
    }
} 