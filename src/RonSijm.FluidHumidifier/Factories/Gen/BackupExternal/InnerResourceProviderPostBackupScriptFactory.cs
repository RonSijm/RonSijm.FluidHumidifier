// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderPostBackupScriptFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.PostBackupScript> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.PostBackupScript>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.PostBackupScript Create()
    {
        var postBackupScriptResult = CreatePostBackupScript();
        factoryAction?.Invoke(postBackupScriptResult);

        return postBackupScriptResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.PostBackupScript CreatePostBackupScript()
    {
        var postBackupScriptResult = new Humidifier.BackupExternal.ResourceProviderTypes.PostBackupScript();

        return postBackupScriptResult;
    }

} // End Of Class

public static class InnerResourceProviderPostBackupScriptFactoryExtensions
{
}
