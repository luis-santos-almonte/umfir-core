using System.Threading.Tasks;
using UMFIR.Configuration.Dto;

namespace UMFIR.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
