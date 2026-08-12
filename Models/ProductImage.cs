namespace First_API.Models {
    public class ProductImage
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }

        public Product? Product { get; set; }
    }
}
