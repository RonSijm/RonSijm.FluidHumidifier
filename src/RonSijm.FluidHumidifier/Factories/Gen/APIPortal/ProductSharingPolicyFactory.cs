// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class ProductSharingPolicyFactory(string resourceName = null, Action<Humidifier.APIPortal.ProductSharingPolicy> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.ProductSharingPolicy>(resourceName)
{

    protected override Humidifier.APIPortal.ProductSharingPolicy Create()
    {
        var productSharingPolicyResult = CreateProductSharingPolicy();
        factoryAction?.Invoke(productSharingPolicyResult);

        return productSharingPolicyResult;
    }

    private Humidifier.APIPortal.ProductSharingPolicy CreateProductSharingPolicy()
    {
        var productSharingPolicyResult = new Humidifier.APIPortal.ProductSharingPolicy
        {
            GivenName = InputResourceName,
        };

        return productSharingPolicyResult;
    }

} // End Of Class

public static class ProductSharingPolicyFactoryExtensions
{
}
