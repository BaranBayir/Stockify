using DataAccessLayer;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Core.Exceptions;

namespace BusinessLogicLayer
{
    public class SupplierService
    {
        private SupplierRepository _supplierRepository;
        public SupplierService()
        {
            _supplierRepository = new SupplierRepository();
        }
        public void Add(Supplier supplier)
        {
            ValidateSupplier(supplier);

            List<Supplier> suppliers = _supplierRepository.GetAll();
            if (suppliers.Any(s => s.CompanyName.ToLower() == supplier.CompanyName.ToLower()))
                throw new DuplicateRecordException("Supplier with this company name already exists.");

            supplier.ID = Guid.NewGuid();
            _supplierRepository.Add(supplier);
        }
        public void Update(Supplier supplier)
        {
            ValidateSupplier(supplier);
            _supplierRepository.Update(supplier);
        }
        public void Delete(Supplier supplier)
        {
            _supplierRepository.Delete(supplier.ID);
        }
        public List<Supplier> GetAll()
        {
            return _supplierRepository.GetAll();
        }

        public Supplier GetByID(Guid id)
        {
            if (id == Guid.Empty)
                throw new InvalidIdException("Invalid ID.");

            return _supplierRepository.GetByID(id);
        }
        private void ValidateSupplier(Supplier supplier)
        {
            if (string.IsNullOrWhiteSpace(supplier.CompanyName) || supplier.CompanyName.Length < 3)
                throw new ValidationException("Company name must be at least 3 characters.");
            if (string.IsNullOrWhiteSpace(supplier.PhoneNumber) || supplier.PhoneNumber.Length < 11)
                throw new ValidationException("Phone number must be at least 11 digits.");
        }
    }
}
