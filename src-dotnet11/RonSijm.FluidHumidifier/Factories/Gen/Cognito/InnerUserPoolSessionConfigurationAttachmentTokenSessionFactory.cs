// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory(Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> factoryAction = null) : SubResourceFactory<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession>
{

    protected override Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession Create()
    {
        var tokenSessionResult = CreateTokenSession();
        factoryAction?.Invoke(tokenSessionResult);

        return tokenSessionResult;
    }

    private Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession CreateTokenSession()
    {
        var tokenSessionResult = new Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession();

        return tokenSessionResult;
    }

} // End Of Class

public static class InnerUserPoolSessionConfigurationAttachmentTokenSessionFactoryExtensions
{
}
