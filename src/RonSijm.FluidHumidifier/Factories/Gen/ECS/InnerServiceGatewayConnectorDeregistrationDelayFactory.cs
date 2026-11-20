// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ECS;

public class InnerServiceGatewayConnectorDeregistrationDelayFactory(Action<Humidifier.ECS.ServiceTypes.GatewayConnectorDeregistrationDelay> factoryAction = null) : SubResourceFactory<Humidifier.ECS.ServiceTypes.GatewayConnectorDeregistrationDelay>
{

    protected override Humidifier.ECS.ServiceTypes.GatewayConnectorDeregistrationDelay Create()
    {
        var gatewayConnectorDeregistrationDelayResult = CreateGatewayConnectorDeregistrationDelay();
        factoryAction?.Invoke(gatewayConnectorDeregistrationDelayResult);

        return gatewayConnectorDeregistrationDelayResult;
    }

    private Humidifier.ECS.ServiceTypes.GatewayConnectorDeregistrationDelay CreateGatewayConnectorDeregistrationDelay()
    {
        var gatewayConnectorDeregistrationDelayResult = new Humidifier.ECS.ServiceTypes.GatewayConnectorDeregistrationDelay();

        return gatewayConnectorDeregistrationDelayResult;
    }

} // End Of Class

public static class InnerServiceGatewayConnectorDeregistrationDelayFactoryExtensions
{
}
