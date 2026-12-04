// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class ClusterPeerFactory(string resourceName = null, Action<Humidifier.FSx.ClusterPeer> factoryAction = null) : ResourceFactory<Humidifier.FSx.ClusterPeer>(resourceName)
{

    protected override Humidifier.FSx.ClusterPeer Create()
    {
        var clusterPeerResult = CreateClusterPeer();
        factoryAction?.Invoke(clusterPeerResult);

        return clusterPeerResult;
    }

    private Humidifier.FSx.ClusterPeer CreateClusterPeer()
    {
        var clusterPeerResult = new Humidifier.FSx.ClusterPeer
        {
            GivenName = InputResourceName,
        };

        return clusterPeerResult;
    }

} // End Of Class

public static class ClusterPeerFactoryExtensions
{
}
