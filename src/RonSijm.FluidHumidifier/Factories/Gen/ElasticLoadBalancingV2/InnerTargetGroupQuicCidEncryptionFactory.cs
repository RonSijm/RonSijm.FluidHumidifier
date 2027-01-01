// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ElasticLoadBalancingV2;

public class InnerTargetGroupQuicCidEncryptionFactory(Action<Humidifier.ElasticLoadBalancingV2.TargetGroupTypes.QuicCidEncryption> factoryAction = null) : SubResourceFactory<Humidifier.ElasticLoadBalancingV2.TargetGroupTypes.QuicCidEncryption>
{

    protected override Humidifier.ElasticLoadBalancingV2.TargetGroupTypes.QuicCidEncryption Create()
    {
        var quicCidEncryptionResult = CreateQuicCidEncryption();
        factoryAction?.Invoke(quicCidEncryptionResult);

        return quicCidEncryptionResult;
    }

    private Humidifier.ElasticLoadBalancingV2.TargetGroupTypes.QuicCidEncryption CreateQuicCidEncryption()
    {
        var quicCidEncryptionResult = new Humidifier.ElasticLoadBalancingV2.TargetGroupTypes.QuicCidEncryption();

        return quicCidEncryptionResult;
    }

} // End Of Class

public static class InnerTargetGroupQuicCidEncryptionFactoryExtensions
{
}
