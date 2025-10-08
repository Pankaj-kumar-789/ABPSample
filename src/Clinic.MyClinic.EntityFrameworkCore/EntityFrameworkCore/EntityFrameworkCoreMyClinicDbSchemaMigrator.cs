using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Clinic.MyClinic.Data;
using Volo.Abp.DependencyInjection;

namespace Clinic.MyClinic.EntityFrameworkCore;

public class EntityFrameworkCoreMyClinicDbSchemaMigrator
    : IMyClinicDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreMyClinicDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the MyClinicDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<MyClinicDbContext>()
            .Database
            .MigrateAsync();
    }
}
