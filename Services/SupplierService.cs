using First_API.Models;
using First_API.Contracts;

namespace First_API.Services
{
    public class SupplierService
    {
        private static List<Supplier> _suppliers = new List<Supplier>();

        public List<Supplier> GetAll()
        {
            return _suppliers;
        }

        public Supplier? GetById(Guid id)
        {
            return _suppliers.FirstOrDefault(s => s.SupplierId == id);
        }

        public Supplier Create(CreateSupplierRequest request)
        {
            var supplier = new Supplier
            {
                SupplierId = Guid.NewGuid(),
                Name = request.Name,
                Country = request.Country,
                ContactEmail = request.ContactEmail,
                PhoneNumber = request.PhoneNumber,
                IsActive = true
            };

            _suppliers.Add(supplier);

            return supplier;
        }

        public bool Deactivate(Guid id)
        {
            var supplier = _suppliers.FirstOrDefault(s => s.SupplierId == id);

            if (supplier == null)
            {
                return false;
            }

            supplier.IsActive = false;
            return true;
        }
    }
}
