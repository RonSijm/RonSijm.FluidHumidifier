// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowRtmpPushSettingsFactory(Action<Humidifier.MediaConnect.FlowTypes.RtmpPushSettings> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowTypes.RtmpPushSettings>
{

    internal InnerFlowRtmpPushNamingConfigurationFactory NamingConfigurationFactory { get; set; }

    protected override Humidifier.MediaConnect.FlowTypes.RtmpPushSettings Create()
    {
        var rtmpPushSettingsResult = CreateRtmpPushSettings();
        factoryAction?.Invoke(rtmpPushSettingsResult);

        return rtmpPushSettingsResult;
    }

    private Humidifier.MediaConnect.FlowTypes.RtmpPushSettings CreateRtmpPushSettings()
    {
        var rtmpPushSettingsResult = new Humidifier.MediaConnect.FlowTypes.RtmpPushSettings();

        return rtmpPushSettingsResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.FlowTypes.RtmpPushSettings result)
    {
        base.CreateChildren(result);

        result.NamingConfiguration ??= NamingConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerFlowRtmpPushSettingsFactoryExtensions
{
    public static CombinedResult<InnerFlowRtmpPushSettingsFactory, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration(this InnerFlowRtmpPushSettingsFactory parentFactory, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null)
    {
        parentFactory.NamingConfigurationFactory = new InnerFlowRtmpPushNamingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NamingConfigurationFactory);
    }

    public static CombinedResult<InnerFlowRtmpPushSettingsFactory, T1, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1>(this CombinedResult<InnerFlowRtmpPushSettingsFactory, T1> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushSettingsFactory, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1>(this CombinedResult<T1, InnerFlowRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFlowRtmpPushSettingsFactory, T1, T2, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<InnerFlowRtmpPushSettingsFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushSettingsFactory, T2, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<T1, InnerFlowRtmpPushSettingsFactory, T2> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowRtmpPushSettingsFactory, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerFlowRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFlowRtmpPushSettingsFactory, T1, T2, T3, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<InnerFlowRtmpPushSettingsFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushSettingsFactory, T2, T3, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerFlowRtmpPushSettingsFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowRtmpPushSettingsFactory, T3, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerFlowRtmpPushSettingsFactory, T3> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowRtmpPushSettingsFactory, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFlowRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFlowRtmpPushSettingsFactory, T1, T2, T3, T4, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerFlowRtmpPushSettingsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushSettingsFactory, T2, T3, T4, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerFlowRtmpPushSettingsFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowRtmpPushSettingsFactory, T3, T4, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFlowRtmpPushSettingsFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowRtmpPushSettingsFactory, T4, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFlowRtmpPushSettingsFactory, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFlowRtmpPushSettingsFactory, InnerFlowRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFlowRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T5, subFactoryAction).T2);
}
