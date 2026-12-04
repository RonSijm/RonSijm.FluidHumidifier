// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppAppWebFactory(Action<Humidifier.AmplifyGen3.AppTypes.AppWeb> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.AppWeb>
{

    internal InnerAppBuildConfigFactory BuildConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.AppTypes.AppWeb Create()
    {
        var appWebResult = CreateAppWeb();
        factoryAction?.Invoke(appWebResult);

        return appWebResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.AppWeb CreateAppWeb()
    {
        var appWebResult = new Humidifier.AmplifyGen3.AppTypes.AppWeb();

        return appWebResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.AppTypes.AppWeb result)
    {
        base.CreateChildren(result);

        result.BuildConfig ??= BuildConfigFactory?.Build();
    }

} // End Of Class

public static class InnerAppAppWebFactoryExtensions
{
    public static CombinedResult<InnerAppAppWebFactory, InnerAppBuildConfigFactory> WithBuildConfig(this InnerAppAppWebFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null)
    {
        parentFactory.BuildConfigFactory = new InnerAppBuildConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.BuildConfigFactory);
    }

    public static CombinedResult<InnerAppAppWebFactory, T1, InnerAppBuildConfigFactory> WithBuildConfig<T1>(this CombinedResult<InnerAppAppWebFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithBuildConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppWebFactory, InnerAppBuildConfigFactory> WithBuildConfig<T1>(this CombinedResult<T1, InnerAppAppWebFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithBuildConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppWebFactory, T1, T2, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2>(this CombinedResult<InnerAppAppWebFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppWebFactory, T2, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2>(this CombinedResult<T1, InnerAppAppWebFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppWebFactory, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2>(this CombinedResult<T1, T2, InnerAppAppWebFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppWebFactory, T1, T2, T3, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3>(this CombinedResult<InnerAppAppWebFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppWebFactory, T2, T3, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3>(this CombinedResult<T1, InnerAppAppWebFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppWebFactory, T3, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppAppWebFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAppWebFactory, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppAppWebFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppWebFactory, T1, T2, T3, T4, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3, T4>(this CombinedResult<InnerAppAppWebFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppWebFactory, T2, T3, T4, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppAppWebFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppWebFactory, T3, T4, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppAppWebFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAppWebFactory, T4, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppAppWebFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppAppWebFactory, InnerAppBuildConfigFactory> WithBuildConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppAppWebFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuildConfig(combinedResult.T5, subFactoryAction).T2);
}
