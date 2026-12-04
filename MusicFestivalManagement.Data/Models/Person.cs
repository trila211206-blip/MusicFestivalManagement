
using System;
using System.Net.Mail;

namespace MusicFestivalManagement.Data.Models
{
    // Base class containing information shared by all roles.
    public abstract class Person
    {
        private string _name = string.Empty;
        private string _telephone = string.Empty;
        private string _email = string.Empty;

        public int PersonID { get; set; }

        public string Name
        {
            get => _name;
            set => _name = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Name cannot be empty.")
                : value.Trim();
        }

        public string Telephone
        {
            get => _telephone;
            set => _telephone = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Telephone cannot be empty.")
                : value.Trim();
        }

        public string Email
        {
            get => _email;
            set
            {
                string email = value?.Trim() ?? "";

                if (!MailAddress.TryCreate(email, out var address)
                    || !string.Equals(address.Address, email,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Invalid email address.");
                }

                _email = email;
            }
        }

        // Each child class defines its own role.
        public abstract string Role { get; }

        // Child classes can override this method.
        public virtual string GetDetails()
        {
            return $"{PersonID} - {Name} - {Role} - {Email}";
        }
    }
}
