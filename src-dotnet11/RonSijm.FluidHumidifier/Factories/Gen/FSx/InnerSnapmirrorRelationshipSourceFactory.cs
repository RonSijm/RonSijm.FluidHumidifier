// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class InnerSnapmirrorRelationshipSourceFactory(Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> factoryAction = null) : SubResourceFactory<Humidifier.FSx.SnapmirrorRelationshipTypes.Source>
{

    protected override Humidifier.FSx.SnapmirrorRelationshipTypes.Source Create()
    {
        var sourceResult = CreateSource();
        factoryAction?.Invoke(sourceResult);

        return sourceResult;
    }

    private Humidifier.FSx.SnapmirrorRelationshipTypes.Source CreateSource()
    {
        var sourceResult = new Humidifier.FSx.SnapmirrorRelationshipTypes.Source();

        return sourceResult;
    }

} // End Of Class

public static class InnerSnapmirrorRelationshipSourceFactoryExtensions
{
}
