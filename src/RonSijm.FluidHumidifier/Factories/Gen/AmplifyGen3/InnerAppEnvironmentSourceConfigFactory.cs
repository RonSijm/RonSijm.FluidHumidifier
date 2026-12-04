// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppEnvironmentSourceConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.EnvironmentSourceConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.EnvironmentSourceConfig>
{

    internal InnerAppGitSourceFactory GitSourceFactory { get; set; }

    protected override Humidifier.AmplifyGen3.AppTypes.EnvironmentSourceConfig Create()
    {
        var environmentSourceConfigResult = CreateEnvironmentSourceConfig();
        factoryAction?.Invoke(environmentSourceConfigResult);

        return environmentSourceConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.EnvironmentSourceConfig CreateEnvironmentSourceConfig()
    {
        var environmentSourceConfigResult = new Humidifier.AmplifyGen3.AppTypes.EnvironmentSourceConfig();

        return environmentSourceConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.AppTypes.EnvironmentSourceConfig result)
    {
        base.CreateChildren(result);

        result.GitSource ??= GitSourceFactory?.Build();
    }

} // End Of Class

public static class InnerAppEnvironmentSourceConfigFactoryExtensions
{
    public static CombinedResult<InnerAppEnvironmentSourceConfigFactory, InnerAppGitSourceFactory> WithGitSource(this InnerAppEnvironmentSourceConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null)
    {
        parentFactory.GitSourceFactory = new InnerAppGitSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.GitSourceFactory);
    }

    public static CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1, InnerAppGitSourceFactory> WithGitSource<T1>(this CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory, InnerAppGitSourceFactory> WithGitSource<T1>(this CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1, T2, InnerAppGitSourceFactory> WithGitSource<T1, T2>(this CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory, T2, InnerAppGitSourceFactory> WithGitSource<T1, T2>(this CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentSourceConfigFactory, InnerAppGitSourceFactory> WithGitSource<T1, T2>(this CombinedResult<T1, T2, InnerAppEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1, T2, T3, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory, T2, T3, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentSourceConfigFactory, T3, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppEnvironmentSourceConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppEnvironmentSourceConfigFactory, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1, T2, T3, T4, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<InnerAppEnvironmentSourceConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory, T2, T3, T4, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppEnvironmentSourceConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentSourceConfigFactory, T3, T4, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppEnvironmentSourceConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppEnvironmentSourceConfigFactory, T4, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppEnvironmentSourceConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppEnvironmentSourceConfigFactory, InnerAppGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T5, subFactoryAction).T2);
}
