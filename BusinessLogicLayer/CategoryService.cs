using DataAccessLayer;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Core.Exceptions;

namespace BusinessLogicLayer
{
    public class CategoryService
    {
        private CategoryRepository _categoryRepository;
        public CategoryService()
        {
            _categoryRepository = new CategoryRepository();
        }
        public void Add(Category category)
        {
            ValidateCategory(category);

            List<Category> categories = _categoryRepository.GetAll();
            if (categories.Any(c => c.CategoryName.ToLower() == category.CategoryName.ToLower()))
            {
                throw new DuplicateRecordException("Category with this name already exists.");
            }

            category.ID = Guid.NewGuid();
            _categoryRepository.Add(category);
        }
        public void Update(Category category)
        {
            ValidateCategory(category);
            _categoryRepository.Update(category);
        }
        public void Delete(Category category)
        {
            _categoryRepository.Delete(category.ID);
        }
        public List<Category> GetAll()
        {
            return _categoryRepository.GetAll();
        }

        public Category GetByID(Guid id)
        {
            if (id == Guid.Empty)
                throw new InvalidIdException("Invalid ID.");

            return _categoryRepository.GetByID(id);
        }
        private void ValidateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
                throw new ValidationException("Category name cannot be empty.");

            if (category.CategoryName.Length < 2)
                throw new ValidationException("Category name must be at least 2 characters.");
        }
    }
}
