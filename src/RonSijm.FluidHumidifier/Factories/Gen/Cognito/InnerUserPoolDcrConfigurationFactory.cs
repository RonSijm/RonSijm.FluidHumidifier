// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class InnerUserPoolDcrConfigurationFactory(Action<Humidifier.Cognito.UserPoolTypes.DcrConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Cognito.UserPoolTypes.DcrConfiguration>
{

    protected override Humidifier.Cognito.UserPoolTypes.DcrConfiguration Create()
    {
        var dcrConfigurationResult = CreateDcrConfiguration();
        factoryAction?.Invoke(dcrConfigurationResult);

        return dcrConfigurationResult;
    }

    private Humidifier.Cognito.UserPoolTypes.DcrConfiguration CreateDcrConfiguration()
    {
        var dcrConfigurationResult = new Humidifier.Cognito.UserPoolTypes.DcrConfiguration();

        return dcrConfigurationResult;
    }

} // End Of Class

public static class InnerUserPoolDcrConfigurationFactoryExtensions
{
}
