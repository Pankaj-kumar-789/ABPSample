using Clinic.MyClinic.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Clinic.MyClinic.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(MyClinicEntityFrameworkCoreModule),
    typeof(MyClinicApplicationContractsModule)
    )]
public class MyClinicDbMigratorModule : AbpModule
{
}
