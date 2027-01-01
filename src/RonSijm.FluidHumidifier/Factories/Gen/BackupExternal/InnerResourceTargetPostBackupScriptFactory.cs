// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceTargetPostBackupScriptFactory(Action<Humidifier.BackupExternal.ResourceTargetTypes.PostBackupScript> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceTargetTypes.PostBackupScript>
{

    protected override Humidifier.BackupExternal.ResourceTargetTypes.PostBackupScript Create()
    {
        var postBackupScriptResult = CreatePostBackupScript();
        factoryAction?.Invoke(postBackupScriptResult);

        return postBackupScriptResult;
    }

    private Humidifier.BackupExternal.ResourceTargetTypes.PostBackupScript CreatePostBackupScript()
    {
        var postBackupScriptResult = new Humidifier.BackupExternal.ResourceTargetTypes.PostBackupScript();

        return postBackupScriptResult;
    }

} // End Of Class

public static class InnerResourceTargetPostBackupScriptFactoryExtensions
{
}
