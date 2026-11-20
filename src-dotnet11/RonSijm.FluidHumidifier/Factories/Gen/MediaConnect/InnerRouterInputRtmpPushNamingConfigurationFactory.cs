// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerRouterInputRtmpPushNamingConfigurationFactory(Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration>
{

    internal InnerRouterInputManualRtmpPushNamingConfigurationFactory ManualFactory { get; set; }

    protected override Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration Create()
    {
        var rtmpPushNamingConfigurationResult = CreateRtmpPushNamingConfiguration();
        factoryAction?.Invoke(rtmpPushNamingConfigurationResult);

        return rtmpPushNamingConfigurationResult;
    }

    private Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration CreateRtmpPushNamingConfiguration()
    {
        var rtmpPushNamingConfigurationResult = new Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration();

        return rtmpPushNamingConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration result)
    {
        base.CreateChildren(result);

        result.Manual ??= ManualFactory?.Build();
    }

} // End Of Class

public static class InnerRouterInputRtmpPushNamingConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual(this InnerRouterInputRtmpPushNamingConfigurationFactory parentFactory, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null)
    {
        parentFactory.ManualFactory = new InnerRouterInputManualRtmpPushNamingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ManualFactory);
    }

    public static CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1>(this CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1>(this CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1, T2, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory, T2, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterInputRtmpPushNamingConfigurationFactory, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2>(this CombinedResult<T1, T2, InnerRouterInputRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1, T2, T3, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory, T2, T3, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterInputRtmpPushNamingConfigurationFactory, T3, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, T2, InnerRouterInputRtmpPushNamingConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushNamingConfigurationFactory, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1, T2, T3, T4, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<InnerRouterInputRtmpPushNamingConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory, T2, T3, T4, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, InnerRouterInputRtmpPushNamingConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterInputRtmpPushNamingConfigurationFactory, T3, T4, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRouterInputRtmpPushNamingConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushNamingConfigurationFactory, T4, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushNamingConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRouterInputRtmpPushNamingConfigurationFactory, InnerRouterInputManualRtmpPushNamingConfigurationFactory> WithManual<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRouterInputRtmpPushNamingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.ManualRtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithManual(combinedResult.T5, subFactoryAction).T2);
}
