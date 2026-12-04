// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Kinesis;

public class InnerQueueQueueStartingPositionFactory(Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> factoryAction = null) : SubResourceFactory<Humidifier.Kinesis.QueueTypes.QueueStartingPosition>
{

    protected override Humidifier.Kinesis.QueueTypes.QueueStartingPosition Create()
    {
        var queueStartingPositionResult = CreateQueueStartingPosition();
        factoryAction?.Invoke(queueStartingPositionResult);

        return queueStartingPositionResult;
    }

    private Humidifier.Kinesis.QueueTypes.QueueStartingPosition CreateQueueStartingPosition()
    {
        var queueStartingPositionResult = new Humidifier.Kinesis.QueueTypes.QueueStartingPosition();

        return queueStartingPositionResult;
    }

} // End Of Class

public static class InnerQueueQueueStartingPositionFactoryExtensions
{
}
