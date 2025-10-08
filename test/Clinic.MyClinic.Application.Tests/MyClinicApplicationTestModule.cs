using Volo.Abp.Modularity;

namespace Clinic.MyClinic;

[DependsOn(
    typeof(MyClinicApplicationModule),
    typeof(MyClinicDomainTestModule)
)]
public class MyClinicApplicationTestModule : AbpModule
{

}
