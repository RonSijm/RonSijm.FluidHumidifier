// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class SseConnectTransitGatewayAttachmentFactory(string resourceName = null, Action<Humidifier.NetworkManager.SseConnectTransitGatewayAttachment> factoryAction = null) : ResourceFactory<Humidifier.NetworkManager.SseConnectTransitGatewayAttachment>(resourceName)
{

    protected override Humidifier.NetworkManager.SseConnectTransitGatewayAttachment Create()
    {
        var sseConnectTransitGatewayAttachmentResult = CreateSseConnectTransitGatewayAttachment();
        factoryAction?.Invoke(sseConnectTransitGatewayAttachmentResult);

        return sseConnectTransitGatewayAttachmentResult;
    }

    private Humidifier.NetworkManager.SseConnectTransitGatewayAttachment CreateSseConnectTransitGatewayAttachment()
    {
        var sseConnectTransitGatewayAttachmentResult = new Humidifier.NetworkManager.SseConnectTransitGatewayAttachment
        {
            GivenName = InputResourceName,
        };

        return sseConnectTransitGatewayAttachmentResult;
    }

} // End Of Class

public static class SseConnectTransitGatewayAttachmentFactoryExtensions
{
}
