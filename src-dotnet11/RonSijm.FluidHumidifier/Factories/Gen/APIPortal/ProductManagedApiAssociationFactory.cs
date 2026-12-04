// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class ProductManagedApiAssociationFactory(string resourceName = null, Action<Humidifier.APIPortal.ProductManagedApiAssociation> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.ProductManagedApiAssociation>(resourceName)
{

    protected override Humidifier.APIPortal.ProductManagedApiAssociation Create()
    {
        var productManagedApiAssociationResult = CreateProductManagedApiAssociation();
        factoryAction?.Invoke(productManagedApiAssociationResult);

        return productManagedApiAssociationResult;
    }

    private Humidifier.APIPortal.ProductManagedApiAssociation CreateProductManagedApiAssociation()
    {
        var productManagedApiAssociationResult = new Humidifier.APIPortal.ProductManagedApiAssociation
        {
            GivenName = InputResourceName,
        };

        return productManagedApiAssociationResult;
    }

} // End Of Class

public static class ProductManagedApiAssociationFactoryExtensions
{
}
