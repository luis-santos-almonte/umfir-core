using Abp.Authorization;
using Abp.Runtime.Session;
using System.Threading.Tasks;
using UMFIR.Configuration.Dto;

namespace UMFIR.Configuration
{
    [AbpAuthorize]
    public class ConfigurationAppService : UMFIRAppServiceBase, IConfigurationAppService
    {
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
    }
}
