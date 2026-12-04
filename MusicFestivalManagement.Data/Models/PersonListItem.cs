
namespace MusicFestivalManagement.Data.Models
{
    // Represents a person record displayed in the table.
    public class PersonListItem
    {
        public int PersonID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Telephone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}