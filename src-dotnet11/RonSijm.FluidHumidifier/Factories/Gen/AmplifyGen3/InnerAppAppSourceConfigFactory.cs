// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppAppSourceConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.AppSourceConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.AppSourceConfig>
{

    internal InnerAppGitLabSourceFactory GitLabSourceFactory { get; set; }

    internal InnerAppGitHubSourceFactory GitHubSourceFactory { get; set; }

    protected override Humidifier.AmplifyGen3.AppTypes.AppSourceConfig Create()
    {
        var appSourceConfigResult = CreateAppSourceConfig();
        factoryAction?.Invoke(appSourceConfigResult);

        return appSourceConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.AppSourceConfig CreateAppSourceConfig()
    {
        var appSourceConfigResult = new Humidifier.AmplifyGen3.AppTypes.AppSourceConfig();

        return appSourceConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.AppTypes.AppSourceConfig result)
    {
        base.CreateChildren(result);

        result.GitLabSource ??= GitLabSourceFactory?.Build();
        result.GitHubSource ??= GitHubSourceFactory?.Build();
    }

} // End Of Class

public static class InnerAppAppSourceConfigFactoryExtensions
{
    public static CombinedResult<InnerAppAppSourceConfigFactory, InnerAppGitLabSourceFactory> WithGitLabSource(this InnerAppAppSourceConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null)
    {
        parentFactory.GitLabSourceFactory = new InnerAppGitLabSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.GitLabSourceFactory);
    }

    public static CombinedResult<InnerAppAppSourceConfigFactory, InnerAppGitHubSourceFactory> WithGitHubSource(this InnerAppAppSourceConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null)
    {
        parentFactory.GitHubSourceFactory = new InnerAppGitHubSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.GitHubSourceFactory);
    }

    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, InnerAppGitLabSourceFactory> WithGitLabSource<T1>(this CombinedResult<InnerAppAppSourceConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitLabSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, InnerAppGitLabSourceFactory> WithGitLabSource<T1>(this CombinedResult<T1, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitLabSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2>(this CombinedResult<InnerAppAppSourceConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2>(this CombinedResult<T1, InnerAppAppSourceConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2>(this CombinedResult<T1, T2, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3>(this CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3>(this CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3, T4, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3, T4>(this CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3, T4, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3, T4, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory, T4, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppAppSourceConfigFactory, InnerAppGitLabSourceFactory> WithGitLabSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitLabSource(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, InnerAppGitHubSourceFactory> WithGitHubSource<T1>(this CombinedResult<InnerAppAppSourceConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitHubSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, InnerAppGitHubSourceFactory> WithGitHubSource<T1>(this CombinedResult<T1, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithGitHubSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2>(this CombinedResult<InnerAppAppSourceConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2>(this CombinedResult<T1, InnerAppAppSourceConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2>(this CombinedResult<T1, T2, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3>(this CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3>(this CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3, T4, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3, T4>(this CombinedResult<InnerAppAppSourceConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3, T4, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppAppSourceConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3, T4, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppAppSourceConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory, T4, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppAppSourceConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppAppSourceConfigFactory, InnerAppGitHubSourceFactory> WithGitHubSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppAppSourceConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGitHubSource(combinedResult.T5, subFactoryAction).T2);
}
