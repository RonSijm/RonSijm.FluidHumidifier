// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class InnerFunctionAcceleratorConfigFactory(Action<Humidifier.Lambda.FunctionTypes.AcceleratorConfig> factoryAction = null) : SubResourceFactory<Humidifier.Lambda.FunctionTypes.AcceleratorConfig>
{

    protected override Humidifier.Lambda.FunctionTypes.AcceleratorConfig Create()
    {
        var acceleratorConfigResult = CreateAcceleratorConfig();
        factoryAction?.Invoke(acceleratorConfigResult);

        return acceleratorConfigResult;
    }

    private Humidifier.Lambda.FunctionTypes.AcceleratorConfig CreateAcceleratorConfig()
    {
        var acceleratorConfigResult = new Humidifier.Lambda.FunctionTypes.AcceleratorConfig();

        return acceleratorConfigResult;
    }

} // End Of Class

public static class InnerFunctionAcceleratorConfigFactoryExtensions
{
}
