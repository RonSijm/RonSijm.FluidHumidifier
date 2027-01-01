// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerRouterOutputFabricConfigurationFactory(Action<Humidifier.MediaConnect.RouterOutputTypes.FabricConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.RouterOutputTypes.FabricConfiguration>
{

    internal InnerRouterOutputFabricSwitchingConfigurationFactory SwitchingConfigurationFactory { get; set; }

    protected override Humidifier.MediaConnect.RouterOutputTypes.FabricConfiguration Create()
    {
        var fabricConfigurationResult = CreateFabricConfiguration();
        factoryAction?.Invoke(fabricConfigurationResult);

        return fabricConfigurationResult;
    }

    private Humidifier.MediaConnect.RouterOutputTypes.FabricConfiguration CreateFabricConfiguration()
    {
        var fabricConfigurationResult = new Humidifier.MediaConnect.RouterOutputTypes.FabricConfiguration();

        return fabricConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.RouterOutputTypes.FabricConfiguration result)
    {
        base.CreateChildren(result);

        result.SwitchingConfiguration ??= SwitchingConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerRouterOutputFabricConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRouterOutputFabricConfigurationFactory, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration(this InnerRouterOutputFabricConfigurationFactory parentFactory, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null)
    {
        parentFactory.SwitchingConfigurationFactory = new InnerRouterOutputFabricSwitchingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SwitchingConfigurationFactory);
    }

    public static CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1>(this CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1>(this CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1, T2, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2>(this CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory, T2, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2>(this CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterOutputFabricConfigurationFactory, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerRouterOutputFabricConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1, T2, T3, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3>(this CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory, T2, T3, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterOutputFabricConfigurationFactory, T3, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerRouterOutputFabricConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterOutputFabricConfigurationFactory, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRouterOutputFabricConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1, T2, T3, T4, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerRouterOutputFabricConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory, T2, T3, T4, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerRouterOutputFabricConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRouterOutputFabricConfigurationFactory, T3, T4, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRouterOutputFabricConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRouterOutputFabricConfigurationFactory, T4, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRouterOutputFabricConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRouterOutputFabricConfigurationFactory, InnerRouterOutputFabricSwitchingConfigurationFactory> WithSwitchingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRouterOutputFabricConfigurationFactory> combinedResult, Action<Humidifier.MediaConnect.RouterOutputTypes.FabricSwitchingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSwitchingConfiguration(combinedResult.T5, subFactoryAction).T2);
}
