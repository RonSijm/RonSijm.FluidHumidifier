// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class InnerEndpointConfigCrossRegionTrafficConfigFactory(Action<Humidifier.SageMaker.EndpointConfigTypes.CrossRegionTrafficConfig> factoryAction = null) : SubResourceFactory<Humidifier.SageMaker.EndpointConfigTypes.CrossRegionTrafficConfig>
{

    protected override Humidifier.SageMaker.EndpointConfigTypes.CrossRegionTrafficConfig Create()
    {
        var crossRegionTrafficConfigResult = CreateCrossRegionTrafficConfig();
        factoryAction?.Invoke(crossRegionTrafficConfigResult);

        return crossRegionTrafficConfigResult;
    }

    private Humidifier.SageMaker.EndpointConfigTypes.CrossRegionTrafficConfig CreateCrossRegionTrafficConfig()
    {
        var crossRegionTrafficConfigResult = new Humidifier.SageMaker.EndpointConfigTypes.CrossRegionTrafficConfig();

        return crossRegionTrafficConfigResult;
    }

} // End Of Class

public static class InnerEndpointConfigCrossRegionTrafficConfigFactoryExtensions
{
}
