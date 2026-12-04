// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerExperimentExperimentConfigFactory(Action<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig>
{

    internal InnerExperimentDatasetExperimentConfigFactory DatasetFactory { get; set; }

    protected override Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig Create()
    {
        var experimentConfigResult = CreateExperimentConfig();
        factoryAction?.Invoke(experimentConfigResult);

        return experimentConfigResult;
    }

    private Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig CreateExperimentConfig()
    {
        var experimentConfigResult = new Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig();

        return experimentConfigResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig result)
    {
        base.CreateChildren(result);

        result.Dataset ??= DatasetFactory?.Build();
    }

} // End Of Class

public static class InnerExperimentExperimentConfigFactoryExtensions
{
    public static CombinedResult<InnerExperimentExperimentConfigFactory, InnerExperimentDatasetExperimentConfigFactory> WithDataset(this InnerExperimentExperimentConfigFactory parentFactory, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null)
    {
        parentFactory.DatasetFactory = new InnerExperimentDatasetExperimentConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DatasetFactory);
    }

    public static CombinedResult<InnerExperimentExperimentConfigFactory, T1, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1>(this CombinedResult<InnerExperimentExperimentConfigFactory, T1> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDataset(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentConfigFactory, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1>(this CombinedResult<T1, InnerExperimentExperimentConfigFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDataset(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentExperimentConfigFactory, T1, T2, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2>(this CombinedResult<InnerExperimentExperimentConfigFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentConfigFactory, T2, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2>(this CombinedResult<T1, InnerExperimentExperimentConfigFactory, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentExperimentConfigFactory, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2>(this CombinedResult<T1, T2, InnerExperimentExperimentConfigFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentExperimentConfigFactory, T1, T2, T3, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3>(this CombinedResult<InnerExperimentExperimentConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentConfigFactory, T2, T3, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3>(this CombinedResult<T1, InnerExperimentExperimentConfigFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentExperimentConfigFactory, T3, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3>(this CombinedResult<T1, T2, InnerExperimentExperimentConfigFactory, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentExperimentConfigFactory, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerExperimentExperimentConfigFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentExperimentConfigFactory, T1, T2, T3, T4, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3, T4>(this CombinedResult<InnerExperimentExperimentConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentExperimentConfigFactory, T2, T3, T4, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3, T4>(this CombinedResult<T1, InnerExperimentExperimentConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentExperimentConfigFactory, T3, T4, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerExperimentExperimentConfigFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentExperimentConfigFactory, T4, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerExperimentExperimentConfigFactory, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerExperimentExperimentConfigFactory, InnerExperimentDatasetExperimentConfigFactory> WithDataset<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerExperimentExperimentConfigFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataset(combinedResult.T5, subFactoryAction).T2);
}
