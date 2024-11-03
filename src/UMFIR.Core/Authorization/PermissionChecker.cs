using Abp.Authorization;
using UMFIR.Authorization.Roles;
using UMFIR.Authorization.Users;

namespace UMFIR.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}
