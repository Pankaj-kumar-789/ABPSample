using Microsoft.AspNetCore.Builder;
using Clinic.MyClinic;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();

builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("Clinic.MyClinic.Web.csproj");
await builder.RunAbpModuleAsync<MyClinicWebTestModule>(applicationName: "Clinic.MyClinic.Web" );

public partial class Program
{
}
