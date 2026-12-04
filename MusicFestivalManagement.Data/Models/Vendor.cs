
using System;
using System.Collections.Generic;
using System.Linq;

namespace MusicFestivalManagement.Data.Models
{
    // Represents a vendor operating at the music festival.
    public class Vendor : Person
    {
        private string _vendorName = string.Empty;

        // Stores the vendor's product categories.
        private readonly List<string> _productCategories = new();

        // Vendor name cannot be empty.
        public string VendorName
        {
            get => _vendorName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException(
                        "Vendor name cannot be empty.");
                }

                _vendorName = value.Trim();
            }
        }

        // Prevents direct modification of the category list.
        public IReadOnlyList<string> ProductCategories =>
            _productCategories.AsReadOnly();

        // Identifies this person as a Vendor.
        public override string Role => "Vendor";

        // Adds a product category after validation.
        public void AddCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                throw new ArgumentException(
                    "Product category cannot be empty.");
            }

            string newCategory = category.Trim();

            if (_productCategories.Any(c =>
                string.Equals(c, newCategory,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException(
                    "This product category already exists.");
            }

            _productCategories.Add(newCategory);
        }

        // Removes an existing product category.
        public void RemoveCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return;
            }

            _productCategories.RemoveAll(c =>
                string.Equals(c, category.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // Demonstrates polymorphism.
        public override string GetDetails()
        {
            return $"{base.GetDetails()} | " +
                   $"Vendor: {VendorName} | " +
                   $"Categories: {string.Join(", ", _productCategories)}";
        }
    }
}
