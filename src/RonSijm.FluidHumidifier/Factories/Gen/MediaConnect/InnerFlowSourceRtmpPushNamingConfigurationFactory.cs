// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowSourceRtmpPushNamingConfigurationFactory(Action<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration>
{

    internal InnerFlowSourceManualRtmpPushNamingConfigurationFactory ManualFactory { get; set; }

    protected override Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration Create()
    {
        var rtmpPushNamingConfigurationResult = CreateRtmpPushNamingConfiguration();
        factoryAction?.Invoke(rtmpPushNamingConfigurationResult);

        return rtmpPushNamingConfigurationResult;
    }

    private Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration CreateRtmpPushNamingConfiguration()
    {
        var rtmpPushNamingConfigurationResult = new Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration();

        return rtmpPushNamingConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.FlowSourceTypes.RtmpPushNamingConfiguration result)
    {
        base.CreateChildren(result);

        result.Manual ??= ManualFactory?.Build();
    }

} // End Of Class

public static class InnerFlowSourceRtmpPushNamingConfigurationFactoryExtensions
{
    public static CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual(this InnerFlowSourceRtmpPushNamingConfigurationFactory parentFactory, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null)
    {
        parentFactory.ManualFactory = new InnerFlowSourceManualRtmpPushNamingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ManualFactory);
    }

    public static CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1>(this CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1>(this CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1, T2, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory, T2, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<T1, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1, T2, T3, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory, T2, T3, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory, T3, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushNamingConfigurationFactory, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1, T2, T3, T4, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<InnerFlowSourceRtmpPushNamingConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory, T2, T3, T4, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, InnerFlowSourceRtmpPushNamingConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory, T3, T4, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFlowSourceRtmpPushNamingConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushNamingConfigurationFactory, T4, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFlowSourceRtmpPushNamingConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFlowSourceRtmpPushNamingConfigurationFactory, InnerFlowSourceManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFlowSourceRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowSourceTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T5, subFactoryAction).T2);
}
