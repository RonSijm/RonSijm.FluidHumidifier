// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ElasticLoadBalancingProxy;

public class CertificateAssociationFactory(string resourceName = null, Action<Humidifier.ElasticLoadBalancingProxy.CertificateAssociation> factoryAction = null) : ResourceFactory<Humidifier.ElasticLoadBalancingProxy.CertificateAssociation>(resourceName)
{

    protected override Humidifier.ElasticLoadBalancingProxy.CertificateAssociation Create()
    {
        var certificateAssociationResult = CreateCertificateAssociation();
        factoryAction?.Invoke(certificateAssociationResult);

        return certificateAssociationResult;
    }

    private Humidifier.ElasticLoadBalancingProxy.CertificateAssociation CreateCertificateAssociation()
    {
        var certificateAssociationResult = new Humidifier.ElasticLoadBalancingProxy.CertificateAssociation
        {
            GivenName = InputResourceName,
        };

        return certificateAssociationResult;
    }

} // End Of Class

public static class CertificateAssociationFactoryExtensions
{
}
