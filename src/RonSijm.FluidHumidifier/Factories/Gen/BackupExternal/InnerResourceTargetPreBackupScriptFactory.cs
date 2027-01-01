// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceTargetPreBackupScriptFactory(Action<Humidifier.BackupExternal.ResourceTargetTypes.PreBackupScript> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceTargetTypes.PreBackupScript>
{

    protected override Humidifier.BackupExternal.ResourceTargetTypes.PreBackupScript Create()
    {
        var preBackupScriptResult = CreatePreBackupScript();
        factoryAction?.Invoke(preBackupScriptResult);

        return preBackupScriptResult;
    }

    private Humidifier.BackupExternal.ResourceTargetTypes.PreBackupScript CreatePreBackupScript()
    {
        var preBackupScriptResult = new Humidifier.BackupExternal.ResourceTargetTypes.PreBackupScript();

        return preBackupScriptResult;
    }

} // End Of Class

public static class InnerResourceTargetPreBackupScriptFactoryExtensions
{
}
