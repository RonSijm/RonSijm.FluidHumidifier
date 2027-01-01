// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderPreBackupScriptFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.PreBackupScript> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.PreBackupScript>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.PreBackupScript Create()
    {
        var preBackupScriptResult = CreatePreBackupScript();
        factoryAction?.Invoke(preBackupScriptResult);

        return preBackupScriptResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.PreBackupScript CreatePreBackupScript()
    {
        var preBackupScriptResult = new Humidifier.BackupExternal.ResourceProviderTypes.PreBackupScript();

        return preBackupScriptResult;
    }

} // End Of Class

public static class InnerResourceProviderPreBackupScriptFactoryExtensions
{
}
