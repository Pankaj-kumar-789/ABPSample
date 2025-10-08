using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Clinic.MyClinic.Pages;

public class Index_Tests : MyClinicWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
