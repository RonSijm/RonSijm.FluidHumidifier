// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class InnerFunctionRuntimeConfigFactory(Action<Humidifier.Lambda.FunctionTypes.RuntimeConfig> factoryAction = null) : SubResourceFactory<Humidifier.Lambda.FunctionTypes.RuntimeConfig>
{

    protected override Humidifier.Lambda.FunctionTypes.RuntimeConfig Create()
    {
        var runtimeConfigResult = CreateRuntimeConfig();
        factoryAction?.Invoke(runtimeConfigResult);

        return runtimeConfigResult;
    }

    private Humidifier.Lambda.FunctionTypes.RuntimeConfig CreateRuntimeConfig()
    {
        var runtimeConfigResult = new Humidifier.Lambda.FunctionTypes.RuntimeConfig();

        return runtimeConfigResult;
    }

} // End Of Class

public static class InnerFunctionRuntimeConfigFactoryExtensions
{
}
