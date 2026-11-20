// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory(Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> factoryAction = null) : SubResourceFactory<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions>
{

    protected override Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions Create()
    {
        var transitGatewayPeeringAttachmentOptionsResult = CreateTransitGatewayPeeringAttachmentOptions();
        factoryAction?.Invoke(transitGatewayPeeringAttachmentOptionsResult);

        return transitGatewayPeeringAttachmentOptionsResult;
    }

    private Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions CreateTransitGatewayPeeringAttachmentOptions()
    {
        var transitGatewayPeeringAttachmentOptionsResult = new Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions();

        return transitGatewayPeeringAttachmentOptionsResult;
    }

} // End Of Class

public static class InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactoryExtensions
{
}
