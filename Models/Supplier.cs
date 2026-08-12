namespace First_API.Models {
    public class Supplier
    {
        public Guid SupplierId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string ContactEmail { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
