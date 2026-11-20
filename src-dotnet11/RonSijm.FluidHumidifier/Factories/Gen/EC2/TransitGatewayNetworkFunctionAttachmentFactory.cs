// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class TransitGatewayNetworkFunctionAttachmentFactory(string resourceName = null, Action<Humidifier.EC2.TransitGatewayNetworkFunctionAttachment> factoryAction = null) : ResourceFactory<Humidifier.EC2.TransitGatewayNetworkFunctionAttachment>(resourceName)
{

    protected override Humidifier.EC2.TransitGatewayNetworkFunctionAttachment Create()
    {
        var transitGatewayNetworkFunctionAttachmentResult = CreateTransitGatewayNetworkFunctionAttachment();
        factoryAction?.Invoke(transitGatewayNetworkFunctionAttachmentResult);

        return transitGatewayNetworkFunctionAttachmentResult;
    }

    private Humidifier.EC2.TransitGatewayNetworkFunctionAttachment CreateTransitGatewayNetworkFunctionAttachment()
    {
        var transitGatewayNetworkFunctionAttachmentResult = new Humidifier.EC2.TransitGatewayNetworkFunctionAttachment
        {
            GivenName = InputResourceName,
        };

        return transitGatewayNetworkFunctionAttachmentResult;
    }

} // End Of Class

public static class TransitGatewayNetworkFunctionAttachmentFactoryExtensions
{
}
