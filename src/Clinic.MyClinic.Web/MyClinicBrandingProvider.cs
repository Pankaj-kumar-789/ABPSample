using Microsoft.Extensions.Localization;
using Clinic.MyClinic.Localization;
using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace Clinic.MyClinic.Web;

[Dependency(ReplaceServices = true)]
public class MyClinicBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<MyClinicResource> _localizer;

    public MyClinicBrandingProvider(IStringLocalizer<MyClinicResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
