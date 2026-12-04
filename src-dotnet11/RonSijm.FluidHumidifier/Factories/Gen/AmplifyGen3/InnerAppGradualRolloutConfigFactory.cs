// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppGradualRolloutConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.GradualRolloutConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.GradualRolloutConfig>
{

    internal InnerAppPresetConfigFactory PresetConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.AppTypes.GradualRolloutConfig Create()
    {
        var gradualRolloutConfigResult = CreateGradualRolloutConfig();
        factoryAction?.Invoke(gradualRolloutConfigResult);

        return gradualRolloutConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.GradualRolloutConfig CreateGradualRolloutConfig()
    {
        var gradualRolloutConfigResult = new Humidifier.AmplifyGen3.AppTypes.GradualRolloutConfig();

        return gradualRolloutConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.AppTypes.GradualRolloutConfig result)
    {
        base.CreateChildren(result);

        result.PresetConfig ??= PresetConfigFactory?.Build();
    }

} // End Of Class

public static class InnerAppGradualRolloutConfigFactoryExtensions
{
    public static CombinedResult<InnerAppGradualRolloutConfigFactory, InnerAppPresetConfigFactory> WithPresetConfig(this InnerAppGradualRolloutConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null)
    {
        parentFactory.PresetConfigFactory = new InnerAppPresetConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PresetConfigFactory);
    }

    public static CombinedResult<InnerAppGradualRolloutConfigFactory, T1, InnerAppPresetConfigFactory> WithPresetConfig<T1>(this CombinedResult<InnerAppGradualRolloutConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppGradualRolloutConfigFactory, InnerAppPresetConfigFactory> WithPresetConfig<T1>(this CombinedResult<T1, InnerAppGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppGradualRolloutConfigFactory, T1, T2, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2>(this CombinedResult<InnerAppGradualRolloutConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppGradualRolloutConfigFactory, T2, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2>(this CombinedResult<T1, InnerAppGradualRolloutConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppGradualRolloutConfigFactory, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2>(this CombinedResult<T1, T2, InnerAppGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppGradualRolloutConfigFactory, T1, T2, T3, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<InnerAppGradualRolloutConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppGradualRolloutConfigFactory, T2, T3, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<T1, InnerAppGradualRolloutConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppGradualRolloutConfigFactory, T3, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppGradualRolloutConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppGradualRolloutConfigFactory, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppGradualRolloutConfigFactory, T1, T2, T3, T4, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<InnerAppGradualRolloutConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppGradualRolloutConfigFactory, T2, T3, T4, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppGradualRolloutConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppGradualRolloutConfigFactory, T3, T4, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppGradualRolloutConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppGradualRolloutConfigFactory, T4, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppGradualRolloutConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppGradualRolloutConfigFactory, InnerAppPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T5, subFactoryAction).T2);
}
