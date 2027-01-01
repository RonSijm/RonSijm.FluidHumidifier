// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class InnerWorkloadIdentityProviderX509Factory(Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> factoryAction = null) : SubResourceFactory<Humidifier.IAM.WorkloadIdentityProviderTypes.X509>
{

    protected override Humidifier.IAM.WorkloadIdentityProviderTypes.X509 Create()
    {
        var x509Result = CreateX509();
        factoryAction?.Invoke(x509Result);

        return x509Result;
    }

    private Humidifier.IAM.WorkloadIdentityProviderTypes.X509 CreateX509()
    {
        var x509Result = new Humidifier.IAM.WorkloadIdentityProviderTypes.X509();

        return x509Result;
    }

} // End Of Class

public static class InnerWorkloadIdentityProviderX509FactoryExtensions
{
}
