// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaTailor;

public class InnerFunctionHlsTagProcessorConfigurationFactory(Action<Humidifier.MediaTailor.FunctionTypes.HlsTagProcessorConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaTailor.FunctionTypes.HlsTagProcessorConfiguration>
{

    protected override Humidifier.MediaTailor.FunctionTypes.HlsTagProcessorConfiguration Create()
    {
        var hlsTagProcessorConfigurationResult = CreateHlsTagProcessorConfiguration();
        factoryAction?.Invoke(hlsTagProcessorConfigurationResult);

        return hlsTagProcessorConfigurationResult;
    }

    private Humidifier.MediaTailor.FunctionTypes.HlsTagProcessorConfiguration CreateHlsTagProcessorConfiguration()
    {
        var hlsTagProcessorConfigurationResult = new Humidifier.MediaTailor.FunctionTypes.HlsTagProcessorConfiguration();

        return hlsTagProcessorConfigurationResult;
    }

} // End Of Class

public static class InnerFunctionHlsTagProcessorConfigurationFactoryExtensions
{
}
