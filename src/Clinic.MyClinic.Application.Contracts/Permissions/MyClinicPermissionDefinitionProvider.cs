using Clinic.MyClinic.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Clinic.MyClinic.Permissions;

public class MyClinicPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(MyClinicPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(MyClinicPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<MyClinicResource>(name);
    }
}
