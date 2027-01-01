// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaTailor;

public class InnerFunctionDashNodeProcessorConfigurationFactory(Action<Humidifier.MediaTailor.FunctionTypes.DashNodeProcessorConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaTailor.FunctionTypes.DashNodeProcessorConfiguration>
{

    protected override Humidifier.MediaTailor.FunctionTypes.DashNodeProcessorConfiguration Create()
    {
        var dashNodeProcessorConfigurationResult = CreateDashNodeProcessorConfiguration();
        factoryAction?.Invoke(dashNodeProcessorConfigurationResult);

        return dashNodeProcessorConfigurationResult;
    }

    private Humidifier.MediaTailor.FunctionTypes.DashNodeProcessorConfiguration CreateDashNodeProcessorConfiguration()
    {
        var dashNodeProcessorConfigurationResult = new Humidifier.MediaTailor.FunctionTypes.DashNodeProcessorConfiguration();

        return dashNodeProcessorConfigurationResult;
    }

} // End Of Class

public static class InnerFunctionDashNodeProcessorConfigurationFactoryExtensions
{
}
