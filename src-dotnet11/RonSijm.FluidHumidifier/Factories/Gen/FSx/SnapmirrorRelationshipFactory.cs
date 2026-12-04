// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class SnapmirrorRelationshipFactory(string resourceName = null, Action<Humidifier.FSx.SnapmirrorRelationship> factoryAction = null) : ResourceFactory<Humidifier.FSx.SnapmirrorRelationship>(resourceName)
{

    internal InnerSnapmirrorRelationshipDestinationFactory DestinationFactory { get; set; }

    internal InnerSnapmirrorRelationshipSourceFactory SourceFactory { get; set; }

    protected override Humidifier.FSx.SnapmirrorRelationship Create()
    {
        var snapmirrorRelationshipResult = CreateSnapmirrorRelationship();
        factoryAction?.Invoke(snapmirrorRelationshipResult);

        return snapmirrorRelationshipResult;
    }

    private Humidifier.FSx.SnapmirrorRelationship CreateSnapmirrorRelationship()
    {
        var snapmirrorRelationshipResult = new Humidifier.FSx.SnapmirrorRelationship
        {
            GivenName = InputResourceName,
        };

        return snapmirrorRelationshipResult;
    }
    public override void CreateChildren(Humidifier.FSx.SnapmirrorRelationship result)
    {
        base.CreateChildren(result);

        result.Destination ??= DestinationFactory?.Build();
        result.Source ??= SourceFactory?.Build();
    }

} // End Of Class

public static class SnapmirrorRelationshipFactoryExtensions
{
    public static CombinedResult<SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipDestinationFactory> WithDestination(this SnapmirrorRelationshipFactory parentFactory, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null)
    {
        parentFactory.DestinationFactory = new InnerSnapmirrorRelationshipDestinationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DestinationFactory);
    }

    public static CombinedResult<SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipSourceFactory> WithSource(this SnapmirrorRelationshipFactory parentFactory, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null)
    {
        parentFactory.SourceFactory = new InnerSnapmirrorRelationshipSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SourceFactory);
    }

    public static CombinedResult<SnapmirrorRelationshipFactory, T1, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1>(this CombinedResult<SnapmirrorRelationshipFactory, T1> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, WithDestination(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1>(this CombinedResult<T1, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, WithDestination(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorRelationshipFactory, T1, T2, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2>(this CombinedResult<SnapmirrorRelationshipFactory, T1, T2> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, T2, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2>(this CombinedResult<T1, SnapmirrorRelationshipFactory, T2> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2>(this CombinedResult<T1, T2, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3>(this CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3>(this CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3>(this CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3>(this CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3, T4, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3, T4>(this CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3, T4, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3, T4>(this CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3, T4, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3, T4>(this CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory, T4, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipDestinationFactory> WithDestination<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Destination> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDestination(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorRelationshipFactory, T1, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1>(this CombinedResult<SnapmirrorRelationshipFactory, T1> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1>(this CombinedResult<T1, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorRelationshipFactory, T1, T2, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2>(this CombinedResult<SnapmirrorRelationshipFactory, T1, T2> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, T2, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2>(this CombinedResult<T1, SnapmirrorRelationshipFactory, T2> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2>(this CombinedResult<T1, T2, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3, T4, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<SnapmirrorRelationshipFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3, T4, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, SnapmirrorRelationshipFactory, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3, T4, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, SnapmirrorRelationshipFactory, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory, T4, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SnapmirrorRelationshipFactory, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SnapmirrorRelationshipFactory, InnerSnapmirrorRelationshipSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SnapmirrorRelationshipFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorRelationshipTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T5, subFactoryAction).T2);
}
