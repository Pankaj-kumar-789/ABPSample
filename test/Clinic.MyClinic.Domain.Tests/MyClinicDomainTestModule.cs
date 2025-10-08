using Volo.Abp.Modularity;

namespace Clinic.MyClinic;

[DependsOn(
    typeof(MyClinicDomainModule),
    typeof(MyClinicTestBaseModule)
)]
public class MyClinicDomainTestModule : AbpModule
{

}
