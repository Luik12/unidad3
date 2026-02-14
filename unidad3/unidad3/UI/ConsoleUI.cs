using unidad3.servicios;

namespace unidad3.UI
{
    public class ConsoleUI
    {
        private readonly IUserService _userService;

        public ConsoleUI(IUserService userService)
        {
            _userService = userService;
        }

        public async Task RunAsync()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();

                Console.Write("¿Cuántos usuarios deseas obtener? ");

                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("Cantidad inválida.");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nObteniendo usuarios");

                var progressTask = ShowProgressAsync();

                var users = await _userService.GetUsersAsync(cantidad);

                await progressTask;

                Console.WriteLine("\n\nUsuarios obtenidos:\n");

                foreach (var user in users)
                {
                    Console.WriteLine($"Nombre : {user.Name}");
                    Console.WriteLine($"Email  : {user.Email}");
                    Console.WriteLine($"Ciudad : {user.City}");
                }

                Console.Write("\n¿Deseas buscar más usuarios? (s/n): ");
                continuar = Console.ReadLine().ToLower() == "s";
            }
        }

        private async Task ShowProgressAsync()
        {
            for (int i = 0; i < 9; i++)
            {
                Console.Write(".");
                await Task.Delay(500);
            }
        }
    }
}
