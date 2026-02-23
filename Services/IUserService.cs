using ASP_NET_MVC_FirstDefaultProject.Models;

namespace ASP_NET_MVC_FirstDefaultProject.Services;

public interface IUserService
{
    bool EmailExists(string email);
    User? ValidateCredentials(string email, string password);
    User CreateUser(string name, string email, string password);
}
