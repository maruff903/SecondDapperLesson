using Domain.Modelse;

namespace Infrastructure.Interface;

public interface IPostsService
{
    
    void AddPosts(Post post);
    List<Post> GetAllPost();
    Post GetPost(int postId);
    void UpdatePost(Post post);
    void DeletePost(int postId);
}
