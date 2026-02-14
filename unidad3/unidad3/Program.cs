using unidad3.servicios;
using unidad3.UI;

class Program
{
    static async Task Main(string[] args)
    {
        var httpClient = new HttpClient();

        IUserService userService = new UserService(httpClient);

        var ui = new ConsoleUI(userService);

        await ui.RunAsync();
    }
}
