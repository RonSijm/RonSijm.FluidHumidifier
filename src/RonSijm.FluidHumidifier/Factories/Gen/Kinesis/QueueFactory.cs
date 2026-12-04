// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Kinesis;

public class QueueFactory(string resourceName = null, Action<Humidifier.Kinesis.Queue> factoryAction = null) : ResourceFactory<Humidifier.Kinesis.Queue>(resourceName)
{

    internal List<InnerQueueQueueStreamConfigurationFactory> StreamConfigurationListFactories { get; set; } = [];

    internal InnerQueueQueueAttributesFactory QueueAttributesFactory { get; set; }

    protected override Humidifier.Kinesis.Queue Create()
    {
        var queueResult = CreateQueue();
        factoryAction?.Invoke(queueResult);

        return queueResult;
    }

    private Humidifier.Kinesis.Queue CreateQueue()
    {
        var queueResult = new Humidifier.Kinesis.Queue
        {
            GivenName = InputResourceName,
        };

        return queueResult;
    }
    public override void CreateChildren(Humidifier.Kinesis.Queue result)
    {
        base.CreateChildren(result);

        result.StreamConfigurationList = StreamConfigurationListFactories.Any() ? StreamConfigurationListFactories.Select(x => x.Build()).ToList() : null;
        result.QueueAttributes ??= QueueAttributesFactory?.Build();
    }

} // End Of Class

public static class QueueFactoryExtensions
{
    public static CombinedResult<QueueFactory, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList(this QueueFactory parentFactory, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null)
    {
        var factory = new InnerQueueQueueStreamConfigurationFactory(subFactoryAction);
        parentFactory.StreamConfigurationListFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<QueueFactory, InnerQueueQueueAttributesFactory> WithQueueAttributes(this QueueFactory parentFactory, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null)
    {
        parentFactory.QueueAttributesFactory = new InnerQueueQueueAttributesFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.QueueAttributesFactory);
    }

    public static CombinedResult<QueueFactory, T1, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1>(this CombinedResult<QueueFactory, T1> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1>(this CombinedResult<T1, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<QueueFactory, T1, T2, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2>(this CombinedResult<QueueFactory, T1, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, T2, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2>(this CombinedResult<T1, QueueFactory, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, QueueFactory, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2>(this CombinedResult<T1, T2, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<QueueFactory, T1, T2, T3, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3>(this CombinedResult<QueueFactory, T1, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, T2, T3, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3>(this CombinedResult<T1, QueueFactory, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, QueueFactory, T3, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3>(this CombinedResult<T1, T2, QueueFactory, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, QueueFactory, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3>(this CombinedResult<T1, T2, T3, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<QueueFactory, T1, T2, T3, T4, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3, T4>(this CombinedResult<QueueFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, T2, T3, T4, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3, T4>(this CombinedResult<T1, QueueFactory, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, QueueFactory, T3, T4, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3, T4>(this CombinedResult<T1, T2, QueueFactory, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, QueueFactory, T4, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, QueueFactory, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, QueueFactory, InnerQueueQueueStreamConfigurationFactory> WithStreamConfigurationList<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueStreamConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStreamConfigurationList(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<QueueFactory, T1, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1>(this CombinedResult<QueueFactory, T1> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, WithQueueAttributes(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1>(this CombinedResult<T1, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, WithQueueAttributes(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<QueueFactory, T1, T2, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2>(this CombinedResult<QueueFactory, T1, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, T2, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2>(this CombinedResult<T1, QueueFactory, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, QueueFactory, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2>(this CombinedResult<T1, T2, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<QueueFactory, T1, T2, T3, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3>(this CombinedResult<QueueFactory, T1, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, T2, T3, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3>(this CombinedResult<T1, QueueFactory, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, QueueFactory, T3, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3>(this CombinedResult<T1, T2, QueueFactory, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, QueueFactory, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3>(this CombinedResult<T1, T2, T3, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<QueueFactory, T1, T2, T3, T4, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3, T4>(this CombinedResult<QueueFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, QueueFactory, T2, T3, T4, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3, T4>(this CombinedResult<T1, QueueFactory, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, QueueFactory, T3, T4, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3, T4>(this CombinedResult<T1, T2, QueueFactory, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, QueueFactory, T4, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, QueueFactory, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, QueueFactory, InnerQueueQueueAttributesFactory> WithQueueAttributes<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, QueueFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithQueueAttributes(combinedResult.T5, subFactoryAction).T2);
}
