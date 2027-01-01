// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderNasShareConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.NasShareConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.NasShareConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.NasShareConfiguration Create()
    {
        var nasShareConfigurationResult = CreateNasShareConfiguration();
        factoryAction?.Invoke(nasShareConfigurationResult);

        return nasShareConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.NasShareConfiguration CreateNasShareConfiguration()
    {
        var nasShareConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.NasShareConfiguration();

        return nasShareConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderNasShareConfigurationFactoryExtensions
{
}
