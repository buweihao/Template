using Core;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TemplateMachine.Services
{
    public partial class UserService : ObservableObject, IUserService
    {
        [ObservableProperty]
        private string _currentUserName = "Guest";

        [ObservableProperty]
        private Role _currentUserRole = Role.Guest;

        public bool HasRole(Role role)
        {
            return CurrentUserRole >= role;
        }
    }
}
