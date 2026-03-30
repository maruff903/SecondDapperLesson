using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _context = new();
    public void AddComment(Comment comment)
    {
        using var conn = _context.Connection();

        var sql = @"INSERT INTO Comments (CommentId, UserId, PostId, Content, CreationDate)
                    VALUES (@CommentId, @UserId, @PostId, @Content, @CreationDate)";

        conn.Execute(sql, comment);
    }


    public void DeleteComment(int commentId)
    {
        using var conn = _context.Connection();

        var sql = @"DELETE FROM Comments WHERE CommentId = @Id";

        conn.Execute(sql, new { Id = commentId });
    }

  
    public List<Comment> GetCommentsOfPosts(int postId)
    {
        using var conn = _context.Connection();

        var sql = @"SELECT * FROM Comments 
                    WHERE PostId = @PostId
                    ORDER BY CreationDate DESC";

        return conn.Query<Comment>(sql, new { PostId = postId }).ToList();
    }

}
