// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerRouterOutputFabricSwitchingConfigurationFactory(Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration>
{

    internal InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory KeyFrameFactory { get; set; }

    protected override Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration Create()
    {
        var fabricSwitchingConfigurationResult = CreateFabricSwitchingConfiguration();
        factoryAction?.Invoke(fabricSwitchingConfigurationResult);

        return fabricSwitchingConfigurationResult;
    }

    private Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration CreateFabricSwitchingConfiguration()
    {
        var fabricSwitchingConfigurationResult = new Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration();

        return fabricSwitchingConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration result)
    {
        base.CreateChildren(result);

        result.KeyFrame ??= KeyFrameFactory?.Build();
    }

} // End Of Class

public static class InnerRouterOutputFabricSwitchingConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame(this InnerRouterOutputFabricSwitchingConfigurationFactory parentFactory, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null)
    {
        parentFactory.KeyFrameFactory = new InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.KeyFrameFactory);
    }

    public static CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1>(this CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithKeyFrame(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1>(this CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithKeyFrame(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1, T2, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2>(this CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory, T2, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2>(this CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterOutputFabricSwitchingConfigurationFactory, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2>(this CombinedResult<T1, T2, InnerRouterOutputFabricSwitchingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1, T2, T3, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3>(this CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory, T2, T3, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3>(this CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterOutputFabricSwitchingConfigurationFactory, T3, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3>(this CombinedResult<T1, T2, InnerRouterOutputFabricSwitchingConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterOutputFabricSwitchingConfigurationFactory, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRouterOutputFabricSwitchingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1, T2, T3, T4, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3, T4>(this CombinedResult<InnerRouterOutputFabricSwitchingConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory, T2, T3, T4, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3, T4>(this CombinedResult<T1, InnerRouterOutputFabricSwitchingConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterOutputFabricSwitchingConfigurationFactory, T3, T4, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRouterOutputFabricSwitchingConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterOutputFabricSwitchingConfigurationFactory, T4, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRouterOutputFabricSwitchingConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRouterOutputFabricSwitchingConfigurationFactory, InnerRouterOutputKeyFrameFabricSwitchingConfigurationFactory> WithKeyFrame<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRouterOutputFabricSwitchingConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.KeyFrameFabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithKeyFrame(combinedResult.T5, subFactoryAction).T2);
}
