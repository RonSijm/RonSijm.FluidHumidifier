// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowSourceRtmpPushSettingsFactory(Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushSettings> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushSettings>
{

    internal InnerFlowSourceRtmpPushNamingConfigurationFactory NamingConfigurationFactory { get; set; }

    protected override Humidifier.MediaConnect.FlowSourceTypes.RtmpPushSettings Create()
    {
        var rtmpPushSettingsResult = CreateRtmpPushSettings();
        factoryAction?.Invoke(rtmpPushSettingsResult);

        return rtmpPushSettingsResult;
    }

    private Humidifier.MediaConnect.FlowSourceTypes.RtmpPushSettings CreateRtmpPushSettings()
    {
        var rtmpPushSettingsResult = new Humidifier.MediaConnect.FlowSourceTypes.RtmpPushSettings();

        return rtmpPushSettingsResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.FlowSourceTypes.RtmpPushSettings result)
    {
        base.CreateChildren(result);

        result.NamingConfiguration ??= NamingConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerFlowSourceRtmpPushSettingsFactoryExtensions
{
    public static CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration(this InnerFlowSourceRtmpPushSettingsFactory parentFactory, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null)
    {
        parentFactory.NamingConfigurationFactory = new InnerFlowSourceRtmpPushNamingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NamingConfigurationFactory);
    }

    public static CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1>(this CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1>(this CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory, T2> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowSourceRtmpPushSettingsFactory, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerFlowSourceRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1, T2, T3, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory, T2, T3, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowSourceRtmpPushSettingsFactory, T3, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerFlowSourceRtmpPushSettingsFactory, T3> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushSettingsFactory, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1, T2, T3, T4, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerFlowSourceRtmpPushSettingsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory, T2, T3, T4, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerFlowSourceRtmpPushSettingsFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowSourceRtmpPushSettingsFactory, T3, T4, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFlowSourceRtmpPushSettingsFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushSettingsFactory, T4, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushSettingsFactory, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFlowSourceRtmpPushSettingsFactory, InnerFlowSourceRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFlowSourceRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T5, subFactoryAction).T2);
}
