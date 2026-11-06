// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.OSIS;

public class InnerPipelineEndpointVpcOptionsFactory(Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> factoryAction = null) : SubResourceFactory<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions>
{

    protected override Humidifier.OSIS.PipelineEndpointTypes.VpcOptions Create()
    {
        var vpcOptionsResult = CreateVpcOptions();
        factoryAction?.Invoke(vpcOptionsResult);

        return vpcOptionsResult;
    }

    private Humidifier.OSIS.PipelineEndpointTypes.VpcOptions CreateVpcOptions()
    {
        var vpcOptionsResult = new Humidifier.OSIS.PipelineEndpointTypes.VpcOptions();

        return vpcOptionsResult;
    }

} // End Of Class

public static class InnerPipelineEndpointVpcOptionsFactoryExtensions
{
}
