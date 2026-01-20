using Core;

namespace TemplateMachine.Services
{
    public interface IUserService
    {
        string CurrentUserName { get; set; }
        Role CurrentUserRole { get; set; }
        bool HasRole(Role role);
    }
}
