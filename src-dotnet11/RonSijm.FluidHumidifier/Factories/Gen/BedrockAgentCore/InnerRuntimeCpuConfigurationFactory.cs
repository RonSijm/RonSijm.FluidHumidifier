// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeCpuConfigurationFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.CpuConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.CpuConfiguration>
{

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.CpuConfiguration Create()
    {
        var cpuConfigurationResult = CreateCpuConfiguration();
        factoryAction?.Invoke(cpuConfigurationResult);

        return cpuConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.CpuConfiguration CreateCpuConfiguration()
    {
        var cpuConfigurationResult = new Humidifier.BedrockAgentCore.RuntimeTypes.CpuConfiguration();

        return cpuConfigurationResult;
    }

} // End Of Class

public static class InnerRuntimeCpuConfigurationFactoryExtensions
{
}
