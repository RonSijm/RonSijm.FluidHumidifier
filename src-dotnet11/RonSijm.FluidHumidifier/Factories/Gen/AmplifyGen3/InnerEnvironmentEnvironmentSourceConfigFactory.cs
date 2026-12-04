// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentEnvironmentSourceConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentSourceConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentSourceConfig>
{

    internal InnerEnvironmentGitSourceFactory GitSourceFactory { get; set; }

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentSourceConfig Create()
    {
        var environmentSourceConfigResult = CreateEnvironmentSourceConfig();
        factoryAction?.Invoke(environmentSourceConfigResult);

        return environmentSourceConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentSourceConfig CreateEnvironmentSourceConfig()
    {
        var environmentSourceConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentSourceConfig();

        return environmentSourceConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentSourceConfig result)
    {
        base.CreateChildren(result);

        result.GitSource ??= GitSourceFactory?.Build();
    }

} // End Of Class

public static class InnerEnvironmentEnvironmentSourceConfigFactoryExtensions
{
    public static CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, InnerEnvironmentGitSourceFactory> WithGitSource(this InnerEnvironmentEnvironmentSourceConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null)
    {
        parentFactory.GitSourceFactory = new InnerEnvironmentGitSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.GitSourceFactory);
    }

    public static CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1, InnerEnvironmentGitSourceFactory> WithGitSource<T1>(this CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory, InnerEnvironmentGitSourceFactory> WithGitSource<T1>(this CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1, T2, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2>(this CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory, T2, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2>(this CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentSourceConfigFactory, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1, T2, T3, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory, T2, T3, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentSourceConfigFactory, T3, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentSourceConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentSourceConfigFactory, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1, T2, T3, T4, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentEnvironmentSourceConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory, T2, T3, T4, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentEnvironmentSourceConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentSourceConfigFactory, T3, T4, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentSourceConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentSourceConfigFactory, T4, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentSourceConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentEnvironmentSourceConfigFactory, InnerEnvironmentGitSourceFactory> WithGitSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentEnvironmentSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitSource(combinedResult.T5, subFactoryAction).T2);
}
