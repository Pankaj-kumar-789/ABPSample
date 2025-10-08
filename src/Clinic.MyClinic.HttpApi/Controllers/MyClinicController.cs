using Clinic.MyClinic.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Clinic.MyClinic.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class MyClinicController : AbpControllerBase
{
    protected MyClinicController()
    {
        LocalizationResource = typeof(MyClinicResource);
    }
}
