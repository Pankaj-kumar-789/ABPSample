using Clinic.MyClinic.Samples;
using Xunit;

namespace Clinic.MyClinic.EntityFrameworkCore.Domains;

[Collection(MyClinicTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<MyClinicEntityFrameworkCoreTestModule>
{

}
