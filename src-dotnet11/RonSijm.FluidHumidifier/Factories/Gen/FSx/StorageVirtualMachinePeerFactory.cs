// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class StorageVirtualMachinePeerFactory(string resourceName = null, Action<Humidifier.FSx.StorageVirtualMachinePeer> factoryAction = null) : ResourceFactory<Humidifier.FSx.StorageVirtualMachinePeer>(resourceName)
{

    protected override Humidifier.FSx.StorageVirtualMachinePeer Create()
    {
        var storageVirtualMachinePeerResult = CreateStorageVirtualMachinePeer();
        factoryAction?.Invoke(storageVirtualMachinePeerResult);

        return storageVirtualMachinePeerResult;
    }

    private Humidifier.FSx.StorageVirtualMachinePeer CreateStorageVirtualMachinePeer()
    {
        var storageVirtualMachinePeerResult = new Humidifier.FSx.StorageVirtualMachinePeer
        {
            GivenName = InputResourceName,
        };

        return storageVirtualMachinePeerResult;
    }

} // End Of Class

public static class StorageVirtualMachinePeerFactoryExtensions
{
}
