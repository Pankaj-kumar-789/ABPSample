using Clinic.MyClinic.Samples;
using Xunit;

namespace Clinic.MyClinic.EntityFrameworkCore.Applications;

[Collection(MyClinicTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<MyClinicEntityFrameworkCoreTestModule>
{

}
