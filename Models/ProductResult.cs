namespace GlamoraAPI.Models
{
    public class ProductResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? CategoryId { get; set; } // Optional
        public string Token { get; set; } // Optional for JWT

        public string Name { get; set; }
        public object Data { get; set; }
    }
}
