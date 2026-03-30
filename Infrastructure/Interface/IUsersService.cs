using Domain.Modelse;

namespace Infrastructure.Interface;

public interface IUsersService
{
    void AddUser(User user);
    List<User> GetAllUsers();
    User GetUser(int userId);
    void UpdateUser(User user);
    void DeleteUser(int userId);
}
