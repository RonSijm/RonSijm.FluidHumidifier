// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class RuntimeVersionFactory(string resourceName = null, Action<Humidifier.Lambda.RuntimeVersion> factoryAction = null) : ResourceFactory<Humidifier.Lambda.RuntimeVersion>(resourceName)
{

    protected override Humidifier.Lambda.RuntimeVersion Create()
    {
        var runtimeVersionResult = CreateRuntimeVersion();
        factoryAction?.Invoke(runtimeVersionResult);

        return runtimeVersionResult;
    }

    private Humidifier.Lambda.RuntimeVersion CreateRuntimeVersion()
    {
        var runtimeVersionResult = new Humidifier.Lambda.RuntimeVersion
        {
            GivenName = InputResourceName,
        };

        return runtimeVersionResult;
    }

} // End Of Class

public static class RuntimeVersionFactoryExtensions
{
}
