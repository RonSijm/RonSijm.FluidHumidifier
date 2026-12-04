// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudFront;

public class InnerDistributionTenantDomainMappingFactory(Action<Humidifier.CloudFront.DistributionTenantTypes.DomainMapping> factoryAction = null) : SubResourceFactory<Humidifier.CloudFront.DistributionTenantTypes.DomainMapping>
{

    protected override Humidifier.CloudFront.DistributionTenantTypes.DomainMapping Create()
    {
        var domainMappingResult = CreateDomainMapping();
        factoryAction?.Invoke(domainMappingResult);

        return domainMappingResult;
    }

    private Humidifier.CloudFront.DistributionTenantTypes.DomainMapping CreateDomainMapping()
    {
        var domainMappingResult = new Humidifier.CloudFront.DistributionTenantTypes.DomainMapping();

        return domainMappingResult;
    }

} // End Of Class

public static class InnerDistributionTenantDomainMappingFactoryExtensions
{
}
