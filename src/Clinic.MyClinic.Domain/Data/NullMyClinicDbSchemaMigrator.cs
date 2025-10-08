using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Clinic.MyClinic.Data;

/* This is used if database provider does't define
 * IMyClinicDbSchemaMigrator implementation.
 */
public class NullMyClinicDbSchemaMigrator : IMyClinicDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
