// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DevOpsAgent;

public class InnerAssociationPrivateNetworkAccessFactory(Action<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess> factoryAction = null) : SubResourceFactory<Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess>
{

    protected override Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess Create()
    {
        var privateNetworkAccessResult = CreatePrivateNetworkAccess();
        factoryAction?.Invoke(privateNetworkAccessResult);

        return privateNetworkAccessResult;
    }

    private Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess CreatePrivateNetworkAccess()
    {
        var privateNetworkAccessResult = new Humidifier.DevOpsAgent.AssociationTypes.PrivateNetworkAccess();

        return privateNetworkAccessResult;
    }

} // End Of Class

public static class InnerAssociationPrivateNetworkAccessFactoryExtensions
{
}
