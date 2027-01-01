// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ACMPCA;

public class InnerCertificateAuthorityServiceAffiliationFactory(Action<Humidifier.ACMPCA.CertificateAuthorityTypes.ServiceAffiliation> factoryAction = null) : SubResourceFactory<Humidifier.ACMPCA.CertificateAuthorityTypes.ServiceAffiliation>
{

    protected override Humidifier.ACMPCA.CertificateAuthorityTypes.ServiceAffiliation Create()
    {
        var serviceAffiliationResult = CreateServiceAffiliation();
        factoryAction?.Invoke(serviceAffiliationResult);

        return serviceAffiliationResult;
    }

    private Humidifier.ACMPCA.CertificateAuthorityTypes.ServiceAffiliation CreateServiceAffiliation()
    {
        var serviceAffiliationResult = new Humidifier.ACMPCA.CertificateAuthorityTypes.ServiceAffiliation();

        return serviceAffiliationResult;
    }

} // End Of Class

public static class InnerCertificateAuthorityServiceAffiliationFactoryExtensions
{
}
