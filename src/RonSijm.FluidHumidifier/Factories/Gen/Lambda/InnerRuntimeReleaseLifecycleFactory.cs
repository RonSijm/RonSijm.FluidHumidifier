// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class InnerRuntimeReleaseLifecycleFactory(Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> factoryAction = null) : SubResourceFactory<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle>
{

    protected override Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle Create()
    {
        var releaseLifecycleResult = CreateReleaseLifecycle();
        factoryAction?.Invoke(releaseLifecycleResult);

        return releaseLifecycleResult;
    }

    private Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle CreateReleaseLifecycle()
    {
        var releaseLifecycleResult = new Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle();

        return releaseLifecycleResult;
    }

} // End Of Class

public static class InnerRuntimeReleaseLifecycleFactoryExtensions
{
}
