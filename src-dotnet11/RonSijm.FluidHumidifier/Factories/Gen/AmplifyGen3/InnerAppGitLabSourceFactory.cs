// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppGitLabSourceFactory(Action<Humidifier.AmplifyGen3.AppTypes.GitLabSource> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.GitLabSource>
{

    protected override Humidifier.AmplifyGen3.AppTypes.GitLabSource Create()
    {
        var gitLabSourceResult = CreateGitLabSource();
        factoryAction?.Invoke(gitLabSourceResult);

        return gitLabSourceResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.GitLabSource CreateGitLabSource()
    {
        var gitLabSourceResult = new Humidifier.AmplifyGen3.AppTypes.GitLabSource();

        return gitLabSourceResult;
    }

} // End Of Class

public static class InnerAppGitLabSourceFactoryExtensions
{
}
