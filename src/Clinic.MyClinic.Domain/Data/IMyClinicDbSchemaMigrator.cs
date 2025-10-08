using System.Threading.Tasks;

namespace Clinic.MyClinic.Data;

public interface IMyClinicDbSchemaMigrator
{
    Task MigrateAsync();
}
