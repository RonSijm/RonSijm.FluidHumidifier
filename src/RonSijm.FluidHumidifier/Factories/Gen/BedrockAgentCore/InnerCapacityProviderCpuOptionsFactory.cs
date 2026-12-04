// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerCapacityProviderCpuOptionsFactory(Action<Humidifier.BedrockAgentCore.CapacityProviderTypes.CpuOptions> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.CapacityProviderTypes.CpuOptions>
{

    protected override Humidifier.BedrockAgentCore.CapacityProviderTypes.CpuOptions Create()
    {
        var cpuOptionsResult = CreateCpuOptions();
        factoryAction?.Invoke(cpuOptionsResult);

        return cpuOptionsResult;
    }

    private Humidifier.BedrockAgentCore.CapacityProviderTypes.CpuOptions CreateCpuOptions()
    {
        var cpuOptionsResult = new Humidifier.BedrockAgentCore.CapacityProviderTypes.CpuOptions();

        return cpuOptionsResult;
    }

} // End Of Class

public static class InnerCapacityProviderCpuOptionsFactoryExtensions
{
}
