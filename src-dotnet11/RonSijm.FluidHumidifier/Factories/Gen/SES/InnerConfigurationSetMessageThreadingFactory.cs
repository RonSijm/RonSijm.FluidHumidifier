// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SES;

public class InnerConfigurationSetMessageThreadingFactory(Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> factoryAction = null) : SubResourceFactory<Humidifier.SES.ConfigurationSetTypes.MessageThreading>
{

    protected override Humidifier.SES.ConfigurationSetTypes.MessageThreading Create()
    {
        var messageThreadingResult = CreateMessageThreading();
        factoryAction?.Invoke(messageThreadingResult);

        return messageThreadingResult;
    }

    private Humidifier.SES.ConfigurationSetTypes.MessageThreading CreateMessageThreading()
    {
        var messageThreadingResult = new Humidifier.SES.ConfigurationSetTypes.MessageThreading();

        return messageThreadingResult;
    }

} // End Of Class

public static class InnerConfigurationSetMessageThreadingFactoryExtensions
{
}
