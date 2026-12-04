// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class EndpointPolicyFactory(string resourceName = null, Action<Humidifier.SageMaker.EndpointPolicy> factoryAction = null) : ResourceFactory<Humidifier.SageMaker.EndpointPolicy>(resourceName)
{

    protected override Humidifier.SageMaker.EndpointPolicy Create()
    {
        var endpointPolicyResult = CreateEndpointPolicy();
        factoryAction?.Invoke(endpointPolicyResult);

        return endpointPolicyResult;
    }

    private Humidifier.SageMaker.EndpointPolicy CreateEndpointPolicy()
    {
        var endpointPolicyResult = new Humidifier.SageMaker.EndpointPolicy
        {
            GivenName = InputResourceName,
        };

        return endpointPolicyResult;
    }

} // End Of Class

public static class EndpointPolicyFactoryExtensions
{
}
