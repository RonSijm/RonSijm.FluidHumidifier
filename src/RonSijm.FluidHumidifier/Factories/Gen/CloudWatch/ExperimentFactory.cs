// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class ExperimentFactory(string resourceName = null, Action<Humidifier.CloudWatch.Experiment> factoryAction = null) : ResourceFactory<Humidifier.CloudWatch.Experiment>(resourceName)
{

    internal InnerExperimentExperimentTargetFactory TargetFactory { get; set; }

    internal InnerExperimentExperimentConfigFactory ExperimentConfigFactory { get; set; }

    protected override Humidifier.CloudWatch.Experiment Create()
    {
        var experimentResult = CreateExperiment();
        factoryAction?.Invoke(experimentResult);

        return experimentResult;
    }

    private Humidifier.CloudWatch.Experiment CreateExperiment()
    {
        var experimentResult = new Humidifier.CloudWatch.Experiment
        {
            GivenName = InputResourceName,
        };

        return experimentResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.Experiment result)
    {
        base.CreateChildren(result);

        result.Target ??= TargetFactory?.Build();
        result.ExperimentConfig ??= ExperimentConfigFactory?.Build();
    }

} // End Of Class

public static class ExperimentFactoryExtensions
{
    public static CombinedResult<ExperimentFactory, InnerExperimentExperimentTargetFactory> WithTarget(this ExperimentFactory parentFactory, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null)
    {
        parentFactory.TargetFactory = new InnerExperimentExperimentTargetFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetFactory);
    }

    public static CombinedResult<ExperimentFactory, InnerExperimentExperimentConfigFactory> WithExperimentConfig(this ExperimentFactory parentFactory, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null)
    {
        parentFactory.ExperimentConfigFactory = new InnerExperimentExperimentConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ExperimentConfigFactory);
    }

    public static CombinedResult<ExperimentFactory, T1, InnerExperimentExperimentTargetFactory> WithTarget<T1>(this CombinedResult<ExperimentFactory, T1> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, InnerExperimentExperimentTargetFactory> WithTarget<T1>(this CombinedResult<T1, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ExperimentFactory, T1, T2, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2>(this CombinedResult<ExperimentFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, T2, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2>(this CombinedResult<T1, ExperimentFactory, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExperimentFactory, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2>(this CombinedResult<T1, T2, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ExperimentFactory, T1, T2, T3, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<ExperimentFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, T2, T3, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, ExperimentFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExperimentFactory, T3, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, T2, ExperimentFactory, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExperimentFactory, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, T2, T3, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ExperimentFactory, T1, T2, T3, T4, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<ExperimentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, T2, T3, T4, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, ExperimentFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExperimentFactory, T3, T4, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, ExperimentFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExperimentFactory, T4, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ExperimentFactory, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ExperimentFactory, InnerExperimentExperimentTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ExperimentFactory, T1, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1>(this CombinedResult<ExperimentFactory, T1> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithExperimentConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1>(this CombinedResult<T1, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithExperimentConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ExperimentFactory, T1, T2, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2>(this CombinedResult<ExperimentFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, T2, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2>(this CombinedResult<T1, ExperimentFactory, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExperimentFactory, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2>(this CombinedResult<T1, T2, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ExperimentFactory, T1, T2, T3, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3>(this CombinedResult<ExperimentFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, T2, T3, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3>(this CombinedResult<T1, ExperimentFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExperimentFactory, T3, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3>(this CombinedResult<T1, T2, ExperimentFactory, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExperimentFactory, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ExperimentFactory, T1, T2, T3, T4, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3, T4>(this CombinedResult<ExperimentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExperimentFactory, T2, T3, T4, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3, T4>(this CombinedResult<T1, ExperimentFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExperimentFactory, T3, T4, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, ExperimentFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExperimentFactory, T4, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ExperimentFactory, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ExperimentFactory, InnerExperimentExperimentConfigFactory> WithExperimentConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ExperimentFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExperimentConfig(combinedResult.T5, subFactoryAction).T2);
}
