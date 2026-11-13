// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.GameLift;

public class InnerGameSessionQueueLogConfigurationFactory(Action<Humidifier.GameLift.GameSessionQueueTypes.LogConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.GameLift.GameSessionQueueTypes.LogConfiguration>
{

    protected override Humidifier.GameLift.GameSessionQueueTypes.LogConfiguration Create()
    {
        var logConfigurationResult = CreateLogConfiguration();
        factoryAction?.Invoke(logConfigurationResult);

        return logConfigurationResult;
    }

    private Humidifier.GameLift.GameSessionQueueTypes.LogConfiguration CreateLogConfiguration()
    {
        var logConfigurationResult = new Humidifier.GameLift.GameSessionQueueTypes.LogConfiguration();

        return logConfigurationResult;
    }

} // End Of Class

public static class InnerGameSessionQueueLogConfigurationFactoryExtensions
{
}
