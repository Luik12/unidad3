using System.Text.Json;
using unidad3.modelo;

namespace unidad3.servicios
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<User>> GetUsersAsync(int count)
        {
            var tasks = new List<Task<User>>();

            for (int i = 0; i < count; i++)
            {
                tasks.Add(GetRandomUserAsync());
            }

            var users = await Task.WhenAll(tasks);

            return users.ToList();
        }

        private async Task<User> GetRandomUserAsync()
        {
            int retries = 3;

            while (retries > 0)
            {
                try
                {
                    var response = await _httpClient.GetAsync("https://jsonplaceholder.typicode.com/users");
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();

                    var users = JsonSerializer.Deserialize<List<JsonUser>>(json);

                    var random = new Random();
                    var selected = users[random.Next(users.Count)];

                    return new User
                    {
                        Name = selected.name,
                        Email = selected.email,
                        City = selected.address.city
                    };
                }
                catch
                {
                    retries--;
                    await Task.Delay(100);
                }
            }

            throw new Exception("Error al obtener usuario.");
        }

         
        private class JsonUser
        {
            public string name { get; set; }
            public string email { get; set; }
            public Address address { get; set; }
        }

        private class Address
        {
            public string city { get; set; }
        }
    }
}
