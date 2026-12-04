
using System.Threading.Tasks;
using MusicFestivalManagement.Data.Repositories;

namespace MusicFestivalManagement.BusinessLogic.Services
{
    // Coordinates the database connection test.
    public class DatabaseTestService
    {
        private readonly PersonRepository _repository = new();

        public async Task<int> CountPersonsAsync()
        {
            // Ask the repository to retrieve the count.
            return await _repository.CountPersonsAsync();
        }
    }
}