// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Kinesis;

public class InnerQueueQueueAttributesFactory(Action<Humidifier.Kinesis.QueueTypes.QueueAttributes> factoryAction = null) : SubResourceFactory<Humidifier.Kinesis.QueueTypes.QueueAttributes>
{

    internal InnerQueueDeadLetterConfigurationFactory DeadLetterConfigurationFactory { get; set; }

    protected override Humidifier.Kinesis.QueueTypes.QueueAttributes Create()
    {
        var queueAttributesResult = CreateQueueAttributes();
        factoryAction?.Invoke(queueAttributesResult);

        return queueAttributesResult;
    }

    private Humidifier.Kinesis.QueueTypes.QueueAttributes CreateQueueAttributes()
    {
        var queueAttributesResult = new Humidifier.Kinesis.QueueTypes.QueueAttributes();

        return queueAttributesResult;
    }
    public override void CreateChildren(Humidifier.Kinesis.QueueTypes.QueueAttributes result)
    {
        base.CreateChildren(result);

        result.DeadLetterConfiguration ??= DeadLetterConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerQueueQueueAttributesFactoryExtensions
{
    public static CombinedResult<InnerQueueQueueAttributesFactory, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration(this InnerQueueQueueAttributesFactory parentFactory, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null)
    {
        parentFactory.DeadLetterConfigurationFactory = new InnerQueueDeadLetterConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DeadLetterConfigurationFactory);
    }

    public static CombinedResult<InnerQueueQueueAttributesFactory, T1, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1>(this CombinedResult<InnerQueueQueueAttributesFactory, T1> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueAttributesFactory, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1>(this CombinedResult<T1, InnerQueueQueueAttributesFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerQueueQueueAttributesFactory, T1, T2, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2>(this CombinedResult<InnerQueueQueueAttributesFactory, T1, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueAttributesFactory, T2, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2>(this CombinedResult<T1, InnerQueueQueueAttributesFactory, T2> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueQueueAttributesFactory, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerQueueQueueAttributesFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerQueueQueueAttributesFactory, T1, T2, T3, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3>(this CombinedResult<InnerQueueQueueAttributesFactory, T1, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueAttributesFactory, T2, T3, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerQueueQueueAttributesFactory, T2, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueQueueAttributesFactory, T3, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerQueueQueueAttributesFactory, T3> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerQueueQueueAttributesFactory, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerQueueQueueAttributesFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerQueueQueueAttributesFactory, T1, T2, T3, T4, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerQueueQueueAttributesFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueQueueAttributesFactory, T2, T3, T4, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerQueueQueueAttributesFactory, T2, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueQueueAttributesFactory, T3, T4, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerQueueQueueAttributesFactory, T3, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerQueueQueueAttributesFactory, T4, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerQueueQueueAttributesFactory, T4> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerQueueQueueAttributesFactory, InnerQueueDeadLetterConfigurationFactory> WithDeadLetterConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerQueueQueueAttributesFactory> combinedResult, Action<Humidifier.Kinesis.QueueTypes.DeadLetterConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDeadLetterConfiguration(combinedResult.T5, subFactoryAction).T2);
}
