// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeLinuxOperatingSystemConfigurationFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration>
{

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration Create()
    {
        var linuxOperatingSystemConfigurationResult = CreateLinuxOperatingSystemConfiguration();
        factoryAction?.Invoke(linuxOperatingSystemConfigurationResult);

        return linuxOperatingSystemConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration CreateLinuxOperatingSystemConfiguration()
    {
        var linuxOperatingSystemConfigurationResult = new Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration();

        return linuxOperatingSystemConfigurationResult;
    }

} // End Of Class

public static class InnerRuntimeLinuxOperatingSystemConfigurationFactoryExtensions
{
}
