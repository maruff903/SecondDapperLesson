using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class LikeService : ILikeService
{
    private readonly ApplicationDbContext _context = new();

    public LikeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public void AddLike(Like like)
    {
        using var conn = _context.Connection();

        var sql = @"INSERT INTO Likes (LikeId, UserId, PostId, LikeDate)
                    VALUES (@LikeId, @UserId, @PostId, @LikeDate)";

        conn.Execute(sql, like);


        conn.Execute(
            "UPDATE Posts SET LikesCount = LikesCount + 1 WHERE PostId = @PostId",
            new { like.PostId });
    }

    public void DeleteLike(Like like)
    {
        using var conn = _context.Connection();

        var sql = @"DELETE FROM Likes 
                    WHERE UserId = @UserId AND PostId = @PostId";

        conn.Execute(sql, like);


        conn.Execute(
            "UPDATE Posts SET LikesCount = LikesCount - 1 WHERE PostId = @PostId",
            new { like.PostId });
    }

    public List<Like> GetLikesOfPosts(int postId)
    {
        using var conn = _context.Connection();

        var sql = @"SELECT * FROM Likes WHERE PostId = @PostId";

        return conn.Query<Like>(sql, new { PostId = postId }).ToList();
    }
}
