// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppGitSourceFactory(Action<Humidifier.AmplifyGen3.AppTypes.GitSource> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.GitSource>
{

    protected override Humidifier.AmplifyGen3.AppTypes.GitSource Create()
    {
        var gitSourceResult = CreateGitSource();
        factoryAction?.Invoke(gitSourceResult);

        return gitSourceResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.GitSource CreateGitSource()
    {
        var gitSourceResult = new Humidifier.AmplifyGen3.AppTypes.GitSource();

        return gitSourceResult;
    }

} // End Of Class

public static class InnerAppGitSourceFactoryExtensions
{
}
