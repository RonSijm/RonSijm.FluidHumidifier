// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class InnerSseConnectSseRegionFactory(Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> factoryAction = null) : SubResourceFactory<Humidifier.NetworkManager.SseConnectTypes.SseRegion>
{

    protected override Humidifier.NetworkManager.SseConnectTypes.SseRegion Create()
    {
        var sseRegionResult = CreateSseRegion();
        factoryAction?.Invoke(sseRegionResult);

        return sseRegionResult;
    }

    private Humidifier.NetworkManager.SseConnectTypes.SseRegion CreateSseRegion()
    {
        var sseRegionResult = new Humidifier.NetworkManager.SseConnectTypes.SseRegion();

        return sseRegionResult;
    }

} // End Of Class

public static class InnerSseConnectSseRegionFactoryExtensions
{
}
