using Volo.Abp.Settings;

namespace Clinic.MyClinic.Settings;

public class MyClinicSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(MyClinicSettings.MySetting1));
    }
}
