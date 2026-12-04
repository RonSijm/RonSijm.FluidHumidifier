// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Kinesis;

public class InnerQueueDeadLetterConfigurationFactory(Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration>
{

    protected override Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration Create()
    {
        var deadLetterConfigurationResult = CreateDeadLetterConfiguration();
        factoryAction?.Invoke(deadLetterConfigurationResult);

        return deadLetterConfigurationResult;
    }

    private Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration CreateDeadLetterConfiguration()
    {
        var deadLetterConfigurationResult = new Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration();

        return deadLetterConfigurationResult;
    }

} // End Of Class

public static class InnerQueueDeadLetterConfigurationFactoryExtensions
{
}
