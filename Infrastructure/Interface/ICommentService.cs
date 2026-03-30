using Domain.Modelse;

namespace Infrastructure.Interface;

public interface ICommentService
{
    void AddComment(Comment comment);
    List<Comment> GetCommentsOfPosts(int postId);
    void DeleteComment(int commentId);
}
