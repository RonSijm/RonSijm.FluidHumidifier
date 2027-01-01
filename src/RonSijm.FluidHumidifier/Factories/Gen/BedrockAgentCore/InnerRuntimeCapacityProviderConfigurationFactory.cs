// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeCapacityProviderConfigurationFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.CapacityProviderConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.CapacityProviderConfiguration>
{

    internal InnerRuntimeOperatingSystemConfigurationFactory OperatingSystemConfigurationFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.CapacityProviderConfiguration Create()
    {
        var capacityProviderConfigurationResult = CreateCapacityProviderConfiguration();
        factoryAction?.Invoke(capacityProviderConfigurationResult);

        return capacityProviderConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.CapacityProviderConfiguration CreateCapacityProviderConfiguration()
    {
        var capacityProviderConfigurationResult = new Humidifier.BedrockAgentCore.RuntimeTypes.CapacityProviderConfiguration();

        return capacityProviderConfigurationResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.RuntimeTypes.CapacityProviderConfiguration result)
    {
        base.CreateChildren(result);

        result.OperatingSystemConfiguration ??= OperatingSystemConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerRuntimeCapacityProviderConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration(this InnerRuntimeCapacityProviderConfigurationFactory parentFactory, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null)
    {
        parentFactory.OperatingSystemConfigurationFactory = new InnerRuntimeOperatingSystemConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.OperatingSystemConfigurationFactory);
    }

    public static CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1>(this CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1>(this CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1, T2, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2>(this CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory, T2, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2>(this CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeCapacityProviderConfigurationFactory, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerRuntimeCapacityProviderConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1, T2, T3, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3>(this CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory, T2, T3, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeCapacityProviderConfigurationFactory, T3, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerRuntimeCapacityProviderConfigurationFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeCapacityProviderConfigurationFactory, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRuntimeCapacityProviderConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1, T2, T3, T4, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerRuntimeCapacityProviderConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory, T2, T3, T4, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerRuntimeCapacityProviderConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeCapacityProviderConfigurationFactory, T3, T4, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRuntimeCapacityProviderConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeCapacityProviderConfigurationFactory, T4, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRuntimeCapacityProviderConfigurationFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRuntimeCapacityProviderConfigurationFactory, InnerRuntimeOperatingSystemConfigurationFactory> WithOperatingSystemConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRuntimeCapacityProviderConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.OperatingSystemConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOperatingSystemConfiguration(combinedResult.T5, subFactoryAction).T2);
}
