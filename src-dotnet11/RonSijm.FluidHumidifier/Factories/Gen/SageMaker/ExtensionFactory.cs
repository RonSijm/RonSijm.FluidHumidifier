// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class ExtensionFactory(string resourceName = null, Action<Humidifier.SageMaker.Extension> factoryAction = null) : ResourceFactory<Humidifier.SageMaker.Extension>(resourceName)
{

    protected override Humidifier.SageMaker.Extension Create()
    {
        var extensionResult = CreateExtension();
        factoryAction?.Invoke(extensionResult);

        return extensionResult;
    }

    private Humidifier.SageMaker.Extension CreateExtension()
    {
        var extensionResult = new Humidifier.SageMaker.Extension
        {
            GivenName = InputResourceName,
        };

        return extensionResult;
    }

} // End Of Class

public static class ExtensionFactoryExtensions
{
}
