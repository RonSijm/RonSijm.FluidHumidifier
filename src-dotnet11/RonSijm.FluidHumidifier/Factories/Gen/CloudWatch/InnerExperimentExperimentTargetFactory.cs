// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerExperimentExperimentTargetFactory(Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget>
{

    internal InnerExperimentTargetDefinitionFactory DefinitionFactory { get; set; }

    protected override Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget Create()
    {
        var experimentTargetResult = CreateExperimentTarget();
        factoryAction?.Invoke(experimentTargetResult);

        return experimentTargetResult;
    }

    private Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget CreateExperimentTarget()
    {
        var experimentTargetResult = new Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget();

        return experimentTargetResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget result)
    {
        base.CreateChildren(result);

        result.Definition ??= DefinitionFactory?.Build();
    }

} // End Of Class

public static class InnerExperimentExperimentTargetFactoryExtensions
{
    public static CombinedResult<InnerExperimentExperimentTargetFactory, InnerExperimentTargetDefinitionFactory> WithDefinition(this InnerExperimentExperimentTargetFactory parentFactory, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null)
    {
        parentFactory.DefinitionFactory = new InnerExperimentTargetDefinitionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DefinitionFactory);
    }

    public static CombinedResult<InnerExperimentExperimentTargetFactory, T1, InnerExperimentTargetDefinitionFactory> WithDefinition<T1>(this CombinedResult<InnerExperimentExperimentTargetFactory, T1> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentTargetFactory, InnerExperimentTargetDefinitionFactory> WithDefinition<T1>(this CombinedResult<T1, InnerExperimentExperimentTargetFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentExperimentTargetFactory, T1, T2, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2>(this CombinedResult<InnerExperimentExperimentTargetFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentTargetFactory, T2, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2>(this CombinedResult<T1, InnerExperimentExperimentTargetFactory, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentExperimentTargetFactory, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2>(this CombinedResult<T1, T2, InnerExperimentExperimentTargetFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentExperimentTargetFactory, T1, T2, T3, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3>(this CombinedResult<InnerExperimentExperimentTargetFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentTargetFactory, T2, T3, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3>(this CombinedResult<T1, InnerExperimentExperimentTargetFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentExperimentTargetFactory, T3, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3>(this CombinedResult<T1, T2, InnerExperimentExperimentTargetFactory, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentExperimentTargetFactory, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerExperimentExperimentTargetFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentExperimentTargetFactory, T1, T2, T3, T4, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3, T4>(this CombinedResult<InnerExperimentExperimentTargetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentTargetFactory, T2, T3, T4, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3, T4>(this CombinedResult<T1, InnerExperimentExperimentTargetFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentExperimentTargetFactory, T3, T4, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerExperimentExperimentTargetFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentExperimentTargetFactory, T4, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerExperimentExperimentTargetFactory, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerExperimentExperimentTargetFactory, InnerExperimentTargetDefinitionFactory> WithDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerExperimentExperimentTargetFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDefinition(combinedResult.T5, subFactoryAction).T2);
}
