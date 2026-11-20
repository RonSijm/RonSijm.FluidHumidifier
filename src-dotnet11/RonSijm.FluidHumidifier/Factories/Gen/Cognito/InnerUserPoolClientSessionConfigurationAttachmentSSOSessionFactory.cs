// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory(Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> factoryAction = null) : SubResourceFactory<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession>
{

    protected override Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession Create()
    {
        var sSOSessionResult = CreateSSOSession();
        factoryAction?.Invoke(sSOSessionResult);

        return sSOSessionResult;
    }

    private Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession CreateSSOSession()
    {
        var sSOSessionResult = new Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession();

        return sSOSessionResult;
    }

} // End Of Class

public static class InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactoryExtensions
{
}
