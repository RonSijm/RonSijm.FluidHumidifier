// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Bedrock;

public class InnerDataAutomationLibraryIngestionJobOutputConfigurationFactory(Action<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration>
{

    protected override Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration Create()
    {
        var outputConfigurationResult = CreateOutputConfiguration();
        factoryAction?.Invoke(outputConfigurationResult);

        return outputConfigurationResult;
    }

    private Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration CreateOutputConfiguration()
    {
        var outputConfigurationResult = new Humidifier.Bedrock.DataAutomationLibraryIngestionJobTypes.OutputConfiguration();

        return outputConfigurationResult;
    }

} // End Of Class

public static class InnerDataAutomationLibraryIngestionJobOutputConfigurationFactoryExtensions
{
}
