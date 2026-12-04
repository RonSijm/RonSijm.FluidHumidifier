// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class InnerSnapmirrorRelationshipDestinationFactory(Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> factoryAction = null) : SubResourceFactory<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination>
{

    protected override Humidifier.FSx.SnapmirrorRelationshipTypes.Destination Create()
    {
        var destinationResult = CreateDestination();
        factoryAction?.Invoke(destinationResult);

        return destinationResult;
    }

    private Humidifier.FSx.SnapmirrorRelationshipTypes.Destination CreateDestination()
    {
        var destinationResult = new Humidifier.FSx.SnapmirrorRelationshipTypes.Destination();

        return destinationResult;
    }

} // End Of Class

public static class InnerSnapmirrorRelationshipDestinationFactoryExtensions
{
}
