using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace UMFIR.Controllers
{
    public abstract class UMFIRControllerBase : AbpController
    {
        protected UMFIRControllerBase()
        {
            LocalizationSourceName = UMFIRConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
