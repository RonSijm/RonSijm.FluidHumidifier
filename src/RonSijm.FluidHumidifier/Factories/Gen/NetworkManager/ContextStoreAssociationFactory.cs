// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class ContextStoreAssociationFactory(string resourceName = null, Action<Humidifier.NetworkManager.ContextStoreAssociation> factoryAction = null) : ResourceFactory<Humidifier.NetworkManager.ContextStoreAssociation>(resourceName)
{

    protected override Humidifier.NetworkManager.ContextStoreAssociation Create()
    {
        var contextStoreAssociationResult = CreateContextStoreAssociation();
        factoryAction?.Invoke(contextStoreAssociationResult);

        return contextStoreAssociationResult;
    }

    private Humidifier.NetworkManager.ContextStoreAssociation CreateContextStoreAssociation()
    {
        var contextStoreAssociationResult = new Humidifier.NetworkManager.ContextStoreAssociation
        {
            GivenName = InputResourceName,
        };

        return contextStoreAssociationResult;
    }

} // End Of Class

public static class ContextStoreAssociationFactoryExtensions
{
}
