using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class PostService : IPostsService
{
    private readonly ApplicationDbContext _context = new();

    public PostService(ApplicationDbContext context)
    {
        _context = context;
    }

    public void AddPosts(Post post)
    {
        using var conn = _context.Connection();
        conn.Execute(
            @"INSERT INTO Posts (PostId, UserId, Content, CreationDate, LikesCount)
              VALUES (@PostId, @UserId, @Content, @CreationDate, @LikesCount)", post);
    }

    public List<Post> GetAllPost()
    {
        using var conn = _context.Connection();
        return conn.Query<Post>("SELECT * FROM Posts").ToList();
    }

    public void DeletePost(int id)
    {
        using var conn = _context.Connection();
        conn.Execute("DELETE FROM Posts WHERE PostId=@Id", new { Id = id });
    }


    public Post GetPost(int postId)
    {
        using var connection = _context.Connection();
        return connection.QueryFirst<Post>(
            "SELECT * FROM Posts WHERE PostId = @PostId", new { PostId = postId });
    }

    public void UpdatePost(Post post)
    {
        using var connection = _context.Connection();
        connection.Execute(
            @"UPDATE Posts
              SET Content=@Content, CreationDate=@CreationDate, LikesCount=@LikesCount
              WHERE PostId=@PostId", post);
    }

}
