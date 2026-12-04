
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MusicFestivalManagement.Data.Models;
using MusicFestivalManagement.Data.Repositories;
using System.Linq;
using System.Text;

namespace MusicFestivalManagement.BusinessLogic.Services
{
    // Handles business operations for festival people.
    public class PersonService
    {
        private readonly PersonRepository _repository = new();

        // Retrieves all records.
        public async Task<List<PersonListItem>> GetAllPersonsAsync()
        {
            return await _repository.GetAllPersonsAsync();
        }

        // Retrieves records by a selected role.
        public async Task<List<PersonListItem>> GetPersonsByRoleAsync(
            string role)
        {
            // Only valid festival roles are accepted.
            if (role != "Performer" &&
                role != "Crew" &&
                role != "Vendor")
            {
                throw new ArgumentException("Invalid role selected.");
            }

            return await _repository.GetPersonsByRoleAsync(role);
        }
        // Gets music genres through the repository.
        public async Task<List<string>> GetAvailableGenresAsync()
        {
            return await _repository.GetGenresAsync();
        }
        // Validates and saves a new performer.
        public async Task<int> SavePerformerAsync(
            string name,
            string telephone,
            string email,
            decimal fee,
            IEnumerable<string> genres,
            int? personId = null)
        {
            if (genres == null)
            {
                throw new ArgumentException(
                    "Music genres are required.");
            }

            // Use the domain model and its property validation.
            var performer = new Performer
            {
                Name = name,
                Telephone = telephone,
                Email = email,
                Fee = fee
            };

            foreach (string genre in genres)
            {
                performer.AddGenre(genre);
            }

            // Enforce the coursework business rule.
            if (performer.Genres.Count != 2)
            {
                throw new ArgumentException(
                    "Please select exactly 2 music genres.");
            }

            // Check the database field length limits.
            if (performer.Name.Length > 100)
            {
                throw new ArgumentException(
                    "Name must not exceed 100 characters.");
            }

            if (performer.Telephone.Length > 20)
            {
                throw new ArgumentException(
                    "Telephone must not exceed 20 characters.");
            }

            if (performer.Email.Length > 255)
            {
                throw new ArgumentException(
                    "Email must not exceed 255 characters.");
            }
            if (personId.HasValue)
            {
                return await UpdatePersonAsync(
                    performer, personId.Value);
            }
            return await _repository.AddPerformerAsync(performer);
        }
        // Validates and saves a new crew member.
        public async Task<int> SaveCrewAsync(
            string name,
            string telephone,
            string email,
            decimal hourlyRate,
            string employmentType,
            int weeklyHours,
            int? personId = null)
        {
            // Create and validate the domain object.
            var crew = new Crew
            {
                Name = name,
                Telephone = telephone,
                Email = email,
                HourlyRate = hourlyRate,
                EmploymentType = employmentType,
                WeeklyHours = weeklyHours
            };

            // Validate hours based on employment type.
            crew.ValidateWorkingHours();

            // Check database field limits.
            if (crew.Name.Length > 100)
            {
                throw new ArgumentException(
                    "Name must not exceed 100 characters.");
            }

            if (crew.Telephone.Length > 20)
            {
                throw new ArgumentException(
                    "Telephone must not exceed 20 characters.");
            }

            if (crew.Email.Length > 255)
            {
                throw new ArgumentException(
                    "Email must not exceed 255 characters.");
            }

            if (crew.HourlyRate > 99999999.99m)
            {
                throw new ArgumentException(
                    "Hourly rate is too large.");
            }
            if (personId.HasValue)
            {
                return await UpdatePersonAsync(
                    crew, personId.Value);
            }
            return await _repository.AddCrewAsync(crew);
        }
        // Retrieves available product categories.
        public async Task<List<string>> GetAvailableCategoriesAsync()
        {
            return await _repository.GetCategoriesAsync();
        }
        // Validates and saves a new vendor.
        public async Task<int> SaveVendorAsync(
            string name,
            string telephone,
            string email,
            string vendorName,
            IEnumerable<string> categories,
            int? personId = null)
        {
            if (categories == null)
            {
                throw new ArgumentException(
                    "Product categories are required.");
            }

            // Create a validated domain object.
            var vendor = new Vendor
            {
                Name = name,
                Telephone = telephone,
                Email = email,
                VendorName = vendorName
            };

            foreach (string category in categories)
            {
                vendor.AddCategory(category);
            }

            // Enforce the business rule.
            if (vendor.ProductCategories.Count != 3)
            {
                throw new ArgumentException(
                    "Please select exactly 3 product categories.");
            }

            // Validate database field lengths.
            if (vendor.Name.Length > 100)
            {
                throw new ArgumentException(
                    "Name must not exceed 100 characters.");
            }

            if (vendor.Telephone.Length > 20)
            {
                throw new ArgumentException(
                    "Telephone must not exceed 20 characters.");
            }

            if (vendor.Email.Length > 255)
            {
                throw new ArgumentException(
                    "Email must not exceed 255 characters.");
            }

            if (vendor.VendorName.Length > 120)
            {
                throw new ArgumentException(
                    "Vendor name must not exceed 120 characters.");
            }
            if (personId.HasValue)
            {
                return await UpdatePersonAsync(
                    vendor, personId.Value);
            }
            return await _repository.AddVendorAsync(vendor);
        }
        // Retrieves an existing person for editing.
        public async Task<Person?> GetPersonByIdAsync(int personId)
        {
            if (personId <= 0)
            {
                throw new ArgumentException(
                    "Person ID must be greater than zero.");
            }

            return await _repository.GetPersonByIdAsync(personId);
        }
        // Validates the ID before deleting a person.
        public async Task<bool> DeletePersonAsync(int personId)
        {
            if (personId <= 0)
            {
                throw new ArgumentException(
                    "Person ID must be greater than zero.");
            }

            return await _repository.DeletePersonAsync(personId);
        }
        // Updates a person after business validation.
        private async Task<int> UpdatePersonAsync(
            Person person, int personId)
        {
            if (personId <= 0)
            {
                throw new ArgumentException(
                    "Invalid Person ID.");
            }
            person.PersonID = personId;
            await _repository.UpdatePersonAsync(person);
            return personId;
        }
        // Searches and sorts records using the selected criteria.
        public async Task<List<PersonListItem>> SearchPersonsAsync(
            string role,
            string keyword,
            string sortBy)
        {
            // Retrieve records from the database.
            var persons = role == "All Records"
                ? await GetAllPersonsAsync()
                : await GetPersonsByRoleAsync(role);

            keyword = keyword.Trim();

            // Search by partial name or email.
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                persons = persons.Where(p =>
                    p.Name.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    p.Email.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
            // Apply the selected sorting option.
            return sortBy switch
            {
                "ID Descending" => persons
                    .OrderByDescending(p => p.PersonID)
                    .ToList(),

                "Name A-Z" => persons
                    .OrderBy(p => p.Name)
                    .ToList(),

                "Name Z-A" => persons
                    .OrderByDescending(p => p.Name)
                    .ToList(),

                "Role" => persons
                    .OrderBy(p => p.Role)
                    .ThenBy(p => p.Name)
                    .ToList(),

                _ => persons
                    .OrderBy(p => p.PersonID)
                    .ToList()
            };
        }
        // Converts person records into CSV format.
        public string GenerateCsv(
            IEnumerable<PersonListItem> persons)
        {
            var csv = new StringBuilder();

            // Write column headers.
            csv.AppendLine(
                "PersonID,Name,Telephone,Email,Role");

            // Escape special characters in CSV fields.
            string Escape(string value)
            {
                value ??= string.Empty;

                // Prevent spreadsheet formula injection.
                string trimmed = value.TrimStart();

                if (trimmed.StartsWith("=") ||
                    trimmed.StartsWith("+") ||
                    trimmed.StartsWith("-") ||
                    trimmed.StartsWith("@"))
                {
                    value = "'" + value;
                }

                return "\"" +
                    value.Replace("\"", "\"\"") +
                    "\"";
            }

            // Convert each person into a CSV row.
            foreach (var person in persons)
            {
                csv.AppendLine(string.Join(",",
                    person.PersonID.ToString(),
                    Escape(person.Name),
                    Escape(person.Telephone),
                    Escape(person.Email),
                    Escape(person.Role)));
            }

            return csv.ToString();
        }
    }
}
