// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerRouterInputRtmpPushRouterInputConfigurationFactory(Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushRouterInputConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.RouterInputTypes.RtmpPushRouterInputConfiguration>
{

    internal InnerRouterInputRtmpPushNamingConfigurationFactory NamingConfigurationFactory { get; set; }

    protected override Humidifier.MediaConnect.RouterInputTypes.RtmpPushRouterInputConfiguration Create()
    {
        var rtmpPushRouterInputConfigurationResult = CreateRtmpPushRouterInputConfiguration();
        factoryAction?.Invoke(rtmpPushRouterInputConfigurationResult);

        return rtmpPushRouterInputConfigurationResult;
    }

    private Humidifier.MediaConnect.RouterInputTypes.RtmpPushRouterInputConfiguration CreateRtmpPushRouterInputConfiguration()
    {
        var rtmpPushRouterInputConfigurationResult = new Humidifier.MediaConnect.RouterInputTypes.RtmpPushRouterInputConfiguration();

        return rtmpPushRouterInputConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.RouterInputTypes.RtmpPushRouterInputConfiguration result)
    {
        base.CreateChildren(result);

        result.NamingConfiguration ??= NamingConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerRouterInputRtmpPushRouterInputConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration(this InnerRouterInputRtmpPushRouterInputConfigurationFactory parentFactory, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null)
    {
        parentFactory.NamingConfigurationFactory = new InnerRouterInputRtmpPushNamingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NamingConfigurationFactory);
    }

    public static CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1>(this CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1>(this CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1, T2, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T2, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterInputRtmpPushRouterInputConfigurationFactory, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerRouterInputRtmpPushRouterInputConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1, T2, T3, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T2, T3, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T3, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushRouterInputConfigurationFactory, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushRouterInputConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1, T2, T3, T4, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerRouterInputRtmpPushRouterInputConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T2, T3, T4, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T3, T4, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T4, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRouterInputRtmpPushRouterInputConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRouterInputRtmpPushRouterInputConfigurationFactory, InnerRouterInputRtmpPushNamingConfigurationFactory> WithNamingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRouterInputRtmpPushRouterInputConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterInputTypes.RtmpPushNamingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNamingConfiguration(combinedResult.T5, subFactoryAction).T2);
}
