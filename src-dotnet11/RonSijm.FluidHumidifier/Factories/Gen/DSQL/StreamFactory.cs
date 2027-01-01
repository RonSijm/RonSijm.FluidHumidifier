// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class StreamFactory(string resourceName = null, Action<Humidifier.DSQL.Stream> factoryAction = null) : ResourceFactory<Humidifier.DSQL.Stream>(resourceName)
{

    internal InnerStreamTargetDefinitionFactory TargetDefinitionFactory { get; set; }

    protected override Humidifier.DSQL.Stream Create()
    {
        var streamResult = CreateStream();
        factoryAction?.Invoke(streamResult);

        return streamResult;
    }

    private Humidifier.DSQL.Stream CreateStream()
    {
        var streamResult = new Humidifier.DSQL.Stream
        {
            GivenName = InputResourceName,
        };

        return streamResult;
    }
    public override void CreateChildren(Humidifier.DSQL.Stream result)
    {
        base.CreateChildren(result);

        result.TargetDefinition ??= TargetDefinitionFactory?.Build();
    }

} // End Of Class

public static class StreamFactoryExtensions
{
    public static CombinedResult<StreamFactory, InnerStreamTargetDefinitionFactory> WithTargetDefinition(this StreamFactory parentFactory, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null)
    {
        parentFactory.TargetDefinitionFactory = new InnerStreamTargetDefinitionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetDefinitionFactory);
    }

    public static CombinedResult<StreamFactory, T1, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1>(this CombinedResult<StreamFactory, T1> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StreamFactory, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1>(this CombinedResult<T1, StreamFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<StreamFactory, T1, T2, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2>(this CombinedResult<StreamFactory, T1, T2> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StreamFactory, T2, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2>(this CombinedResult<T1, StreamFactory, T2> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StreamFactory, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2>(this CombinedResult<T1, T2, StreamFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<StreamFactory, T1, T2, T3, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3>(this CombinedResult<StreamFactory, T1, T2, T3> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StreamFactory, T2, T3, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3>(this CombinedResult<T1, StreamFactory, T2, T3> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StreamFactory, T3, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3>(this CombinedResult<T1, T2, StreamFactory, T3> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StreamFactory, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3>(this CombinedResult<T1, T2, T3, StreamFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<StreamFactory, T1, T2, T3, T4, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3, T4>(this CombinedResult<StreamFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StreamFactory, T2, T3, T4, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3, T4>(this CombinedResult<T1, StreamFactory, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StreamFactory, T3, T4, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, StreamFactory, T3, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StreamFactory, T4, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, StreamFactory, T4> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, StreamFactory, InnerStreamTargetDefinitionFactory> WithTargetDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, StreamFactory> combinedResult, Action<Humidifier.DSQL.StreamTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetDefinition(combinedResult.T5, subFactoryAction).T2);
}
