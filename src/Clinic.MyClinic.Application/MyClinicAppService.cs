using System;
using System.Collections.Generic;
using System.Text;
using Clinic.MyClinic.Localization;
using Volo.Abp.Application.Services;

namespace Clinic.MyClinic;

/* Inherit your application services from this class.
 */
public abstract class MyClinicAppService : ApplicationService
{
    protected MyClinicAppService()
    {
        LocalizationResource = typeof(MyClinicResource);
    }
}
