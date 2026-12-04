// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerExperimentDatasetExperimentConfigFactory(Action<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig>
{

    protected override Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig Create()
    {
        var datasetExperimentConfigResult = CreateDatasetExperimentConfig();
        factoryAction?.Invoke(datasetExperimentConfigResult);

        return datasetExperimentConfigResult;
    }

    private Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig CreateDatasetExperimentConfig()
    {
        var datasetExperimentConfigResult = new Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig();

        return datasetExperimentConfigResult;
    }

} // End Of Class

public static class InnerExperimentDatasetExperimentConfigFactoryExtensions
{
}
