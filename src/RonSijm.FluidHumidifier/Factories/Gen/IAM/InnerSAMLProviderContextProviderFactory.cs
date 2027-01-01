// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class InnerSAMLProviderContextProviderFactory(Action<Humidifier.IAM.SAMLProviderTypes.ContextProvider> factoryAction = null) : SubResourceFactory<Humidifier.IAM.SAMLProviderTypes.ContextProvider>
{

    protected override Humidifier.IAM.SAMLProviderTypes.ContextProvider Create()
    {
        var contextProviderResult = CreateContextProvider();
        factoryAction?.Invoke(contextProviderResult);

        return contextProviderResult;
    }

    private Humidifier.IAM.SAMLProviderTypes.ContextProvider CreateContextProvider()
    {
        var contextProviderResult = new Humidifier.IAM.SAMLProviderTypes.ContextProvider();

        return contextProviderResult;
    }

} // End Of Class

public static class InnerSAMLProviderContextProviderFactoryExtensions
{
}
