// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerEventSourceLogConfigurationFactory(Action<Humidifier.EventsV2.EventSourceTypes.LogConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.EventSourceTypes.LogConfiguration>
{

    protected override Humidifier.EventsV2.EventSourceTypes.LogConfiguration Create()
    {
        var logConfigurationResult = CreateLogConfiguration();
        factoryAction?.Invoke(logConfigurationResult);

        return logConfigurationResult;
    }

    private Humidifier.EventsV2.EventSourceTypes.LogConfiguration CreateLogConfiguration()
    {
        var logConfigurationResult = new Humidifier.EventsV2.EventSourceTypes.LogConfiguration();

        return logConfigurationResult;
    }

} // End Of Class

public static class InnerEventSourceLogConfigurationFactoryExtensions
{
}
