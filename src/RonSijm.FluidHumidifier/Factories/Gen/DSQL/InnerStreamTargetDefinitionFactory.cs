// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class InnerStreamTargetDefinitionFactory(Action<Humidifier.DSQL.StreamTypes.TargetDefinition> factoryAction = null) : SubResourceFactory<Humidifier.DSQL.StreamTypes.TargetDefinition>
{

    internal InnerStreamKinesisTargetDefinitionFactory KinesisFactory { get; set; }

    protected override Humidifier.DSQL.StreamTypes.TargetDefinition Create()
    {
        var targetDefinitionResult = CreateTargetDefinition();
        factoryAction?.Invoke(targetDefinitionResult);

        return targetDefinitionResult;
    }

    private Humidifier.DSQL.StreamTypes.TargetDefinition CreateTargetDefinition()
    {
        var targetDefinitionResult = new Humidifier.DSQL.StreamTypes.TargetDefinition();

        return targetDefinitionResult;
    }
    public override void CreateChildren(Humidifier.DSQL.StreamTypes.TargetDefinition result)
    {
        base.CreateChildren(result);

        result.Kinesis ??= KinesisFactory?.Build();
    }

} // End Of Class

public static class InnerStreamTargetDefinitionFactoryExtensions
{
    public static CombinedResult<InnerStreamTargetDefinitionFactory, InnerStreamKinesisTargetDefinitionFactory> WithKinesis(this InnerStreamTargetDefinitionFactory parentFactory, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null)
    {
        parentFactory.KinesisFactory = new InnerStreamKinesisTargetDefinitionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.KinesisFactory);
    }

    public static CombinedResult<InnerStreamTargetDefinitionFactory, T1, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1>(this CombinedResult<InnerStreamTargetDefinitionFactory, T1> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithKinesis(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStreamTargetDefinitionFactory, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1>(this CombinedResult<T1, InnerStreamTargetDefinitionFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithKinesis(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerStreamTargetDefinitionFactory, T1, T2, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2>(this CombinedResult<InnerStreamTargetDefinitionFactory, T1, T2> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStreamTargetDefinitionFactory, T2, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2>(this CombinedResult<T1, InnerStreamTargetDefinitionFactory, T2> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStreamTargetDefinitionFactory, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2>(this CombinedResult<T1, T2, InnerStreamTargetDefinitionFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerStreamTargetDefinitionFactory, T1, T2, T3, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3>(this CombinedResult<InnerStreamTargetDefinitionFactory, T1, T2, T3> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStreamTargetDefinitionFactory, T2, T3, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3>(this CombinedResult<T1, InnerStreamTargetDefinitionFactory, T2, T3> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStreamTargetDefinitionFactory, T3, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3>(this CombinedResult<T1, T2, InnerStreamTargetDefinitionFactory, T3> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStreamTargetDefinitionFactory, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerStreamTargetDefinitionFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerStreamTargetDefinitionFactory, T1, T2, T3, T4, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3, T4>(this CombinedResult<InnerStreamTargetDefinitionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStreamTargetDefinitionFactory, T2, T3, T4, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3, T4>(this CombinedResult<T1, InnerStreamTargetDefinitionFactory, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStreamTargetDefinitionFactory, T3, T4, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerStreamTargetDefinitionFactory, T3, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStreamTargetDefinitionFactory, T4, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerStreamTargetDefinitionFactory, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerStreamTargetDefinitionFactory, InnerStreamKinesisTargetDefinitionFactory> WithKinesis<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerStreamTargetDefinitionFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKinesis(combinedResult.T5, subFactoryAction).T2);
}
