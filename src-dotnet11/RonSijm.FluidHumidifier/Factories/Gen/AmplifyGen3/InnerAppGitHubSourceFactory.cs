// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppGitHubSourceFactory(Action<Humidifier.AmplifyGen3.AppTypes.GitHubSource> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.GitHubSource>
{

    protected override Humidifier.AmplifyGen3.AppTypes.GitHubSource Create()
    {
        var gitHubSourceResult = CreateGitHubSource();
        factoryAction?.Invoke(gitHubSourceResult);

        return gitHubSourceResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.GitHubSource CreateGitHubSource()
    {
        var gitHubSourceResult = new Humidifier.AmplifyGen3.AppTypes.GitHubSource();

        return gitHubSourceResult;
    }

} // End Of Class

public static class InnerAppGitHubSourceFactoryExtensions
{
}
