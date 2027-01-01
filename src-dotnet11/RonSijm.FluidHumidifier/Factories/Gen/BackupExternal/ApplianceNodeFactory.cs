// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class ApplianceNodeFactory(string resourceName = null, Action<Humidifier.BackupExternal.ApplianceNode> factoryAction = null) : ResourceFactory<Humidifier.BackupExternal.ApplianceNode>(resourceName)
{

    protected override Humidifier.BackupExternal.ApplianceNode Create()
    {
        var applianceNodeResult = CreateApplianceNode();
        factoryAction?.Invoke(applianceNodeResult);

        return applianceNodeResult;
    }

    private Humidifier.BackupExternal.ApplianceNode CreateApplianceNode()
    {
        var applianceNodeResult = new Humidifier.BackupExternal.ApplianceNode
        {
            GivenName = InputResourceName,
        };

        return applianceNodeResult;
    }

} // End Of Class

public static class ApplianceNodeFactoryExtensions
{
}
