// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Kinesis;

public class InnerQueueQueueStreamConfigurationFactory(Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration>
{

    internal InnerQueueQueueStartingPositionFactory StartingPositionFactory { get; set; }

    protected override Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration Create()
    {
        var queueStreamConfigurationResult = CreateQueueStreamConfiguration();
        factoryAction?.Invoke(queueStreamConfigurationResult);

        return queueStreamConfigurationResult;
    }

    private Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration CreateQueueStreamConfiguration()
    {
        var queueStreamConfigurationResult = new Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration();

        return queueStreamConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration result)
    {
        base.CreateChildren(result);

        result.StartingPosition ??= StartingPositionFactory?.Build();
    }

} // End Of Class

public static class InnerQueueQueueStreamConfigurationFactoryExtensions
{
    public static CombinedResult<InnerQueueQueueStreamConfigurationFactory, InnerQueueQueueStartingPositionFactory> WithStartingPosition(this InnerQueueQueueStreamConfigurationFactory parentFactory, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null)
    {
        parentFactory.StartingPositionFactory = new InnerQueueQueueStartingPositionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.StartingPositionFactory);
    }

    public static CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1>(this CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, WithStartingPosition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1>(this CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, WithStartingPosition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1, T2, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2>(this CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory, T2, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2>(this CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueQueueStreamConfigurationFactory, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2>(this CombinedResult<T1, T2, InnerQueueQueueStreamConfigurationFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1, T2, T3, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3>(this CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory, T2, T3, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3>(this CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueQueueStreamConfigurationFactory, T3, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3>(this CombinedResult<T1, T2, InnerQueueQueueStreamConfigurationFactory, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerQueueQueueStreamConfigurationFactory, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerQueueQueueStreamConfigurationFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1, T2, T3, T4, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3, T4>(this CombinedResult<InnerQueueQueueStreamConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory, T2, T3, T4, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3, T4>(this CombinedResult<T1, InnerQueueQueueStreamConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueQueueStreamConfigurationFactory, T3, T4, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerQueueQueueStreamConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerQueueQueueStreamConfigurationFactory, T4, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerQueueQueueStreamConfigurationFactory, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerQueueQueueStreamConfigurationFactory, InnerQueueQueueStartingPositionFactory> WithStartingPosition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerQueueQueueStreamConfigurationFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStartingPosition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStartingPosition(combinedResult.T5, subFactoryAction).T2);
}
