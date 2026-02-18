using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class StudentApiService
    {
        private readonly HttpClient http;
        public StudentApiService(HttpClient http)
        {
            this.http = http;
        }
        public async Task<List<StudentApi>> GetStudents()
        {
            var result = await http.GetFromJsonAsync<List<StudentApi>>("http://localhost:5096/api/Students");

            return result ?? new List<StudentApi>();

        }
    }
}
