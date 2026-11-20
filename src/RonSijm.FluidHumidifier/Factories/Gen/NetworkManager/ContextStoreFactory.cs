// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class ContextStoreFactory(string resourceName = null, Action<Humidifier.NetworkManager.ContextStore> factoryAction = null) : ResourceFactory<Humidifier.NetworkManager.ContextStore>(resourceName)
{

    protected override Humidifier.NetworkManager.ContextStore Create()
    {
        var contextStoreResult = CreateContextStore();
        factoryAction?.Invoke(contextStoreResult);

        return contextStoreResult;
    }

    private Humidifier.NetworkManager.ContextStore CreateContextStore()
    {
        var contextStoreResult = new Humidifier.NetworkManager.ContextStore
        {
            GivenName = InputResourceName,
        };

        return contextStoreResult;
    }

} // End Of Class

public static class ContextStoreFactoryExtensions
{
}
