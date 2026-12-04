// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudFront;

public class ConnectionGroupFactory(string resourceName = null, Action<Humidifier.CloudFront.ConnectionGroup> factoryAction = null) : ResourceFactory<Humidifier.CloudFront.ConnectionGroup>(resourceName)
{

    internal InnerConnectionGroupViewerFallbackFactory ViewerFallbackFactory { get; set; }

    protected override Humidifier.CloudFront.ConnectionGroup Create()
    {
        var connectionGroupResult = CreateConnectionGroup();
        factoryAction?.Invoke(connectionGroupResult);

        return connectionGroupResult;
    }

    private Humidifier.CloudFront.ConnectionGroup CreateConnectionGroup()
    {
        var connectionGroupResult = new Humidifier.CloudFront.ConnectionGroup
        {
            GivenName = InputResourceName,
        };

        return connectionGroupResult;
    }
    public override void CreateChildren(Humidifier.CloudFront.ConnectionGroup result)
    {
        base.CreateChildren(result);

        result.ViewerFallback ??= ViewerFallbackFactory?.Build();
    }

} // End Of Class

public static class ConnectionGroupFactoryExtensions
{
    public static CombinedResult<ConnectionGroupFactory, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback(this ConnectionGroupFactory parentFactory, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null)
    {
        parentFactory.ViewerFallbackFactory = new InnerConnectionGroupViewerFallbackFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ViewerFallbackFactory);
    }

    public static CombinedResult<ConnectionGroupFactory, T1, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1>(this CombinedResult<ConnectionGroupFactory, T1> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, WithViewerFallback(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectionGroupFactory, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1>(this CombinedResult<T1, ConnectionGroupFactory> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, WithViewerFallback(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ConnectionGroupFactory, T1, T2, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2>(this CombinedResult<ConnectionGroupFactory, T1, T2> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectionGroupFactory, T2, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2>(this CombinedResult<T1, ConnectionGroupFactory, T2> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectionGroupFactory, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2>(this CombinedResult<T1, T2, ConnectionGroupFactory> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ConnectionGroupFactory, T1, T2, T3, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3>(this CombinedResult<ConnectionGroupFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectionGroupFactory, T2, T3, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3>(this CombinedResult<T1, ConnectionGroupFactory, T2, T3> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectionGroupFactory, T3, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3>(this CombinedResult<T1, T2, ConnectionGroupFactory, T3> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConnectionGroupFactory, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3>(this CombinedResult<T1, T2, T3, ConnectionGroupFactory> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ConnectionGroupFactory, T1, T2, T3, T4, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3, T4>(this CombinedResult<ConnectionGroupFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectionGroupFactory, T2, T3, T4, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3, T4>(this CombinedResult<T1, ConnectionGroupFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectionGroupFactory, T3, T4, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3, T4>(this CombinedResult<T1, T2, ConnectionGroupFactory, T3, T4> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConnectionGroupFactory, T4, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ConnectionGroupFactory, T4> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ConnectionGroupFactory, InnerConnectionGroupViewerFallbackFactory> WithViewerFallback<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ConnectionGroupFactory> combinedResult, Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithViewerFallback(combinedResult.T5, subFactoryAction).T2);
}
