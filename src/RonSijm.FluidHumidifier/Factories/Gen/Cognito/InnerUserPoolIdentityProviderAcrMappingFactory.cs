// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class InnerUserPoolIdentityProviderAcrMappingFactory(Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> factoryAction = null) : SubResourceFactory<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping>
{

    protected override Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping Create()
    {
        var acrMappingResult = CreateAcrMapping();
        factoryAction?.Invoke(acrMappingResult);

        return acrMappingResult;
    }

    private Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping CreateAcrMapping()
    {
        var acrMappingResult = new Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping();

        return acrMappingResult;
    }

} // End Of Class

public static class InnerUserPoolIdentityProviderAcrMappingFactoryExtensions
{
}
