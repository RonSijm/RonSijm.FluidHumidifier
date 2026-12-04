// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class CIMDPolicyFactory(string resourceName = null, Action<Humidifier.Cognito.CIMDPolicy> factoryAction = null) : ResourceFactory<Humidifier.Cognito.CIMDPolicy>(resourceName)
{

    protected override Humidifier.Cognito.CIMDPolicy Create()
    {
        var cIMDPolicyResult = CreateCIMDPolicy();
        factoryAction?.Invoke(cIMDPolicyResult);

        return cIMDPolicyResult;
    }

    private Humidifier.Cognito.CIMDPolicy CreateCIMDPolicy()
    {
        var cIMDPolicyResult = new Humidifier.Cognito.CIMDPolicy
        {
            GivenName = InputResourceName,
        };

        return cIMDPolicyResult;
    }

} // End Of Class

public static class CIMDPolicyFactoryExtensions
{
}
