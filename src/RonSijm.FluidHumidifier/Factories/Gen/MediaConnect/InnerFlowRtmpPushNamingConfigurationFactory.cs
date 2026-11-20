// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowRtmpPushNamingConfigurationFactory(Action<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration>
{

    internal InnerFlowManualRtmpPushNamingConfigurationFactory ManualFactory { get; set; }

    protected override Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration Create()
    {
        var rtmpPushNamingConfigurationResult = CreateRtmpPushNamingConfiguration();
        factoryAction?.Invoke(rtmpPushNamingConfigurationResult);

        return rtmpPushNamingConfigurationResult;
    }

    private Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration CreateRtmpPushNamingConfiguration()
    {
        var rtmpPushNamingConfigurationResult = new Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration();

        return rtmpPushNamingConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.FlowTypes.RtmpPushNamingConfiguration result)
    {
        base.CreateChildren(result);

        result.Manual ??= ManualFactory?.Build();
    }

} // End Of Class

public static class InnerFlowRtmpPushNamingConfigurationFactoryExtensions
{
    public static CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual(this InnerFlowRtmpPushNamingConfigurationFactory parentFactory, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null)
    {
        parentFactory.ManualFactory = new InnerFlowManualRtmpPushNamingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ManualFactory);
    }

    public static CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1>(this CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1>(this CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1, T2, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory, T2, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowRtmpPushNamingConfigurationFactory, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<T1, T2, InnerFlowRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1, T2, T3, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory, T2, T3, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowRtmpPushNamingConfigurationFactory, T3, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, T2, InnerFlowRtmpPushNamingConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowRtmpPushNamingConfigurationFactory, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFlowRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1, T2, T3, T4, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<InnerFlowRtmpPushNamingConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory, T2, T3, T4, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, InnerFlowRtmpPushNamingConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowRtmpPushNamingConfigurationFactory, T3, T4, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFlowRtmpPushNamingConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowRtmpPushNamingConfigurationFactory, T4, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFlowRtmpPushNamingConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFlowRtmpPushNamingConfigurationFactory, InnerFlowManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFlowRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.FlowTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T5, subFactoryAction).T2);
}
