// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.OpenSearchService;

public class ReplicationPeerFactory(string resourceName = null, Action<Humidifier.OpenSearchService.ReplicationPeer> factoryAction = null) : ResourceFactory<Humidifier.OpenSearchService.ReplicationPeer>(resourceName)
{

    protected override Humidifier.OpenSearchService.ReplicationPeer Create()
    {
        var replicationPeerResult = CreateReplicationPeer();
        factoryAction?.Invoke(replicationPeerResult);

        return replicationPeerResult;
    }

    private Humidifier.OpenSearchService.ReplicationPeer CreateReplicationPeer()
    {
        var replicationPeerResult = new Humidifier.OpenSearchService.ReplicationPeer
        {
            GivenName = InputResourceName,
        };

        return replicationPeerResult;
    }

} // End Of Class

public static class ReplicationPeerFactoryExtensions
{
}
