// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Bedrock;

public class DataAutomationLibraryIngestionJobFactory(string resourceName = null, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJob> factoryAction = null) : ResourceFactory<Humidifier.Bedrock.DataAutomationLibraryIngestionJob>(resourceName)
{

    internal InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory OutputConfigurationFactory { get; set; }

    protected override Humidifier.Bedrock.DataAutomationLibraryIngestionJob Create()
    {
        var dataAutomationLibraryIngestionJobResult = CreateDataAutomationLibraryIngestionJob();
        factoryAction?.Invoke(dataAutomationLibraryIngestionJobResult);

        return dataAutomationLibraryIngestionJobResult;
    }

    private Humidifier.Bedrock.DataAutomationLibraryIngestionJob CreateDataAutomationLibraryIngestionJob()
    {
        var dataAutomationLibraryIngestionJobResult = new Humidifier.Bedrock.DataAutomationLibraryIngestionJob
        {
            GivenName = InputResourceName,
        };

        return dataAutomationLibraryIngestionJobResult;
    }
    public override void CreateChildren(Humidifier.Bedrock.DataAutomationLibraryIngestionJob result)
    {
        base.CreateChildren(result);

        result.OutputConfiguration ??= OutputConfigurationFactory?.Build();
    }

} // End Of Class

public static class DataAutomationLibraryIngestionJobFactoryExtensions
{
    public static CombinedResult<DataAutomationLibraryIngestionJobFactory, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration(this DataAutomationLibraryIngestionJobFactory parentFactory, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null)
    {
        parentFactory.OutputConfigurationFactory = new InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.OutputConfigurationFactory);
    }

    public static CombinedResult<DataAutomationLibraryIngestionJobFactory, T1, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1>(this CombinedResult<DataAutomationLibraryIngestionJobFactory, T1> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DataAutomationLibraryIngestionJobFactory, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1>(this CombinedResult<T1, DataAutomationLibraryIngestionJobFactory> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<DataAutomationLibraryIngestionJobFactory, T1, T2, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2>(this CombinedResult<DataAutomationLibraryIngestionJobFactory, T1, T2> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DataAutomationLibraryIngestionJobFactory, T2, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2>(this CombinedResult<T1, DataAutomationLibraryIngestionJobFactory, T2> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DataAutomationLibraryIngestionJobFactory, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2>(this CombinedResult<T1, T2, DataAutomationLibraryIngestionJobFactory> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<DataAutomationLibraryIngestionJobFactory, T1, T2, T3, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3>(this CombinedResult<DataAutomationLibraryIngestionJobFactory, T1, T2, T3> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DataAutomationLibraryIngestionJobFactory, T2, T3, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3>(this CombinedResult<T1, DataAutomationLibraryIngestionJobFactory, T2, T3> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DataAutomationLibraryIngestionJobFactory, T3, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, DataAutomationLibraryIngestionJobFactory, T3> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, DataAutomationLibraryIngestionJobFactory, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, DataAutomationLibraryIngestionJobFactory> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<DataAutomationLibraryIngestionJobFactory, T1, T2, T3, T4, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3, T4>(this CombinedResult<DataAutomationLibraryIngestionJobFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DataAutomationLibraryIngestionJobFactory, T2, T3, T4, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, DataAutomationLibraryIngestionJobFactory, T2, T3, T4> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DataAutomationLibraryIngestionJobFactory, T3, T4, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, DataAutomationLibraryIngestionJobFactory, T3, T4> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, DataAutomationLibraryIngestionJobFactory, T4, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, DataAutomationLibraryIngestionJobFactory, T4> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, DataAutomationLibraryIngestionJobFactory, InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory> WithOutputConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, DataAutomationLibraryIngestionJobFactory> combinedResult, Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutputConfiguration(combinedResult.T5, subFactoryAction).T2);
}
