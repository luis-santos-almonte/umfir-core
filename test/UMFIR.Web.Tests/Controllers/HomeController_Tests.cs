using System.Threading.Tasks;
using UMFIR.Models.TokenAuth;
using UMFIR.Web.Controllers;
using Shouldly;
using Xunit;

namespace UMFIR.Web.Tests.Controllers
{
    public class HomeController_Tests: UMFIRWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}