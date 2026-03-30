using Dapper;
using Domain.Modelse;
using Infrastructure.Data;

public class StatisticService
{
    private readonly ApplicationDbContext _context = new();
    private object context;

    public StatisticService(object context)
    {
        this.context = context;
    }

    public List<User> GetUsersOrderedByRegistration()
    {
        using var conn = _context.Connection();

        var sql = @"SELECT * 
                FROM Users
                ORDER BY RegistrationDate DESC";

        return conn.Query<User>(sql).ToList();
    }
    public int GetLikesCount(int postId)
{
    using var conn = _context.Connection();

    var sql = @"SELECT COUNT(*) 
                FROM Likes 
                WHERE PostId = @PostId";

    return conn.ExecuteScalar<int>(sql, new { PostId = postId });
}
}