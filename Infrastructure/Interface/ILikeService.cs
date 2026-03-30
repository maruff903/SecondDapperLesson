using Domain.Modelse;

namespace Infrastructure.Interface;

public interface ILikeService
{
    void AddLike(Like like);
    List<Like>GetLikesOfPosts(int postId);
    void DeleteLike(Like like);
}
