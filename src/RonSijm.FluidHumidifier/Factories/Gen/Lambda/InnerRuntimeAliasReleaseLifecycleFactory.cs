// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class InnerRuntimeAliasReleaseLifecycleFactory(Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> factoryAction = null) : SubResourceFactory<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle>
{

    protected override Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle Create()
    {
        var releaseLifecycleResult = CreateReleaseLifecycle();
        factoryAction?.Invoke(releaseLifecycleResult);

        return releaseLifecycleResult;
    }

    private Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle CreateReleaseLifecycle()
    {
        var releaseLifecycleResult = new Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle();

        return releaseLifecycleResult;
    }

} // End Of Class

public static class InnerRuntimeAliasReleaseLifecycleFactoryExtensions
{
}
