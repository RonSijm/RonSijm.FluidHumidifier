// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentGradualRolloutConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.GradualRolloutConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.GradualRolloutConfig>
{

    internal InnerEnvironmentPresetConfigFactory PresetConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.GradualRolloutConfig Create()
    {
        var gradualRolloutConfigResult = CreateGradualRolloutConfig();
        factoryAction?.Invoke(gradualRolloutConfigResult);

        return gradualRolloutConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.GradualRolloutConfig CreateGradualRolloutConfig()
    {
        var gradualRolloutConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.GradualRolloutConfig();

        return gradualRolloutConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.EnvironmentTypes.GradualRolloutConfig result)
    {
        base.CreateChildren(result);

        result.PresetConfig ??= PresetConfigFactory?.Build();
    }

} // End Of Class

public static class InnerEnvironmentGradualRolloutConfigFactoryExtensions
{
    public static CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, InnerEnvironmentPresetConfigFactory> WithPresetConfig(this InnerEnvironmentGradualRolloutConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null)
    {
        parentFactory.PresetConfigFactory = new InnerEnvironmentPresetConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PresetConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1>(this CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1>(this CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1, T2, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2>(this CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory, T2, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2>(this CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentGradualRolloutConfigFactory, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1, T2, T3, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory, T2, T3, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentGradualRolloutConfigFactory, T3, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentGradualRolloutConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentGradualRolloutConfigFactory, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1, T2, T3, T4, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentGradualRolloutConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory, T2, T3, T4, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentGradualRolloutConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentGradualRolloutConfigFactory, T3, T4, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentGradualRolloutConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentGradualRolloutConfigFactory, T4, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentGradualRolloutConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentGradualRolloutConfigFactory, InnerEnvironmentPresetConfigFactory> WithPresetConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentGradualRolloutConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPresetConfig(combinedResult.T5, subFactoryAction).T2);
}
