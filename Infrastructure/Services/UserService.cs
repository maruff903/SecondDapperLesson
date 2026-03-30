using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class UserService:IUsersService
{
    private readonly ApplicationDbContext _context = new();
    public void AddUser(User user)
    {
        using var connection = _context.Connection();


        connection.Execute(
            @"INSERT INTO Users (UserId, Username, Email, FullName, RegistrationDate)
              VALUES (@UserId, @Username, @Email, @FullName, @RegistrationDate)", user);
    }

    public List<User> GetAllUsers()
    {
        using var connection = _context.Connection();
        return connection.Query<User>("SELECT * FROM Users").ToList();
    }

    public User GetUser(int id)
    {
        using var connection = _context.Connection();
        return connection.QueryFirst<User>(
            "SELECT * FROM Users WHERE UserId = @Id", new { Id = id });
    }

    public void UpdateUser(User user)
    {
        using var connection = _context.Connection();
        connection.Execute(
            @"UPDATE Users 
              SET Username=@Username, Email=@Email, FullName=@FullName
              WHERE UserId=@UserId", user);
    }

    public void DeleteUser(int id)
    {
        using var connection = _context.Connection();
        connection.Execute("DELETE FROM Users WHERE UserId=@Id", new { Id = id });
    }

}

