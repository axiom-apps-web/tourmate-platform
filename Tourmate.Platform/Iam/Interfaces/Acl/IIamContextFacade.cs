namespace Tourmate.Platform.Iam.Interfaces.Acl;

public interface IIamContextFacade
{
    Task<int> CreateUser(string username, string password, string role, CancellationToken cancellationToken);
    Task<int> FetchUserIdByUsername(string username, CancellationToken cancellationToken);
    Task<string> FetchUsernameByUserId(int userId, CancellationToken cancellationToken);
}