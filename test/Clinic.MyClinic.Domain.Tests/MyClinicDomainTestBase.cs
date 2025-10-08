using Volo.Abp.Modularity;

namespace Clinic.MyClinic;

/* Inherit from this class for your domain layer tests. */
public abstract class MyClinicDomainTestBase<TStartupModule> : MyClinicTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
