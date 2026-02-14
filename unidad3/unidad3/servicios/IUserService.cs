using unidad3.modelo;

namespace unidad3.servicios
{
    public interface IUserService
    {
        Task<List<User>> GetUsersAsync(int count);
    }
}