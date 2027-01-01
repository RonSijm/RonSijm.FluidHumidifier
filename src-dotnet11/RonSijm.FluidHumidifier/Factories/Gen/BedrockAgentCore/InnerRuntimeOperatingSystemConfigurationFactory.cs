// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeOperatingSystemConfigurationFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration>
{

    internal InnerRuntimeLinuxOperatingSystemConfigurationFactory LinuxFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration Create()
    {
        var operatingSystemConfigurationResult = CreateOperatingSystemConfiguration();
        factoryAction?.Invoke(operatingSystemConfigurationResult);

        return operatingSystemConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration CreateOperatingSystemConfiguration()
    {
        var operatingSystemConfigurationResult = new Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration();

        return operatingSystemConfigurationResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration result)
    {
        base.CreateChildren(result);

        result.Linux ??= LinuxFactory?.Build();
    }

} // End Of Class

public static class InnerRuntimeOperatingSystemConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux(this InnerRuntimeOperatingSystemConfigurationFactory parentFactory, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null)
    {
        parentFactory.LinuxFactory = new InnerRuntimeLinuxOperatingSystemConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.LinuxFactory);
    }

    public static CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1>(this CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithLinux(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1>(this CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithLinux(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1, T2, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2>(this CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory, T2, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2>(this CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeOperatingSystemConfigurationFactory, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2>(this CombinedResult<T1, T2, InnerRuntimeOperatingSystemConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1, T2, T3, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3>(this CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory, T2, T3, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3>(this CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeOperatingSystemConfigurationFactory, T3, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3>(this CombinedResult<T1, T2, InnerRuntimeOperatingSystemConfigurationFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeOperatingSystemConfigurationFactory, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRuntimeOperatingSystemConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1, T2, T3, T4, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3, T4>(this CombinedResult<InnerRuntimeOperatingSystemConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory, T2, T3, T4, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3, T4>(this CombinedResult<T1, InnerRuntimeOperatingSystemConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeOperatingSystemConfigurationFactory, T3, T4, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRuntimeOperatingSystemConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeOperatingSystemConfigurationFactory, T4, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRuntimeOperatingSystemConfigurationFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRuntimeOperatingSystemConfigurationFactory, InnerRuntimeLinuxOperatingSystemConfigurationFactory> WithLinux<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRuntimeOperatingSystemConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LinuxOperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLinux(combinedResult.T5, subFactoryAction).T2);
}
