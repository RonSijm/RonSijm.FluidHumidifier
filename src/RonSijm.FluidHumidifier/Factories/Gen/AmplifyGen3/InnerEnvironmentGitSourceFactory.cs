// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentGitSourceFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.GitSource>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.GitSource Create()
    {
        var gitSourceResult = CreateGitSource();
        factoryAction?.Invoke(gitSourceResult);

        return gitSourceResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.GitSource CreateGitSource()
    {
        var gitSourceResult = new Humidifier.AmplifyGen3.EnvironmentTypes.GitSource();

        return gitSourceResult;
    }

} // End Of Class

public static class InnerEnvironmentGitSourceFactoryExtensions
{
}
