// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class InnerOIDCProviderContextProviderFactory(Action<Humidifier.IAM.OIDCProviderTypes.ContextProvider> factoryAction = null) : SubResourceFactory<Humidifier.IAM.OIDCProviderTypes.ContextProvider>
{

    protected override Humidifier.IAM.OIDCProviderTypes.ContextProvider Create()
    {
        var contextProviderResult = CreateContextProvider();
        factoryAction?.Invoke(contextProviderResult);

        return contextProviderResult;
    }

    private Humidifier.IAM.OIDCProviderTypes.ContextProvider CreateContextProvider()
    {
        var contextProviderResult = new Humidifier.IAM.OIDCProviderTypes.ContextProvider();

        return contextProviderResult;
    }

} // End Of Class

public static class InnerOIDCProviderContextProviderFactoryExtensions
{
}
