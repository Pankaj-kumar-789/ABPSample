using Xunit;

namespace Clinic.MyClinic.EntityFrameworkCore;

[CollectionDefinition(MyClinicTestConsts.CollectionDefinitionName)]
public class MyClinicEntityFrameworkCoreCollection : ICollectionFixture<MyClinicEntityFrameworkCoreFixture>
{

}
