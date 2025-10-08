using Clinic.MyClinic.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Clinic.MyClinic.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class MyClinicPageModel : AbpPageModel
{
    protected MyClinicPageModel()
    {
        LocalizationResourceType = typeof(MyClinicResource);
    }
}
