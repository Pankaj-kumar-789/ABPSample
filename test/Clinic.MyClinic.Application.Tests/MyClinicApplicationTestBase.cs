using Volo.Abp.Modularity;

namespace Clinic.MyClinic;

public abstract class MyClinicApplicationTestBase<TStartupModule> : MyClinicTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
