// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudFront;

public class InnerConnectionGroupViewerFallbackFactory(Action<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback> factoryAction = null) : SubResourceFactory<Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback>
{

    protected override Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback Create()
    {
        var viewerFallbackResult = CreateViewerFallback();
        factoryAction?.Invoke(viewerFallbackResult);

        return viewerFallbackResult;
    }

    private Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback CreateViewerFallback()
    {
        var viewerFallbackResult = new Humidifier.CloudFront.ConnectionGroupTypes.ViewerFallback();

        return viewerFallbackResult;
    }

} // End Of Class

public static class InnerConnectionGroupViewerFallbackFactoryExtensions
{
}
