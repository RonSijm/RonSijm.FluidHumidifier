// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class InnerVPCPeeringConnectionVpcPeeringConnectionOptionsFactory(Action<Humidifier.EC2.VPCPeeringConnectionTypes.VpcPeeringConnectionOptions> factoryAction = null) : SubResourceFactory<Humidifier.EC2.VPCPeeringConnectionTypes.VpcPeeringConnectionOptions>
{

    protected override Humidifier.EC2.VPCPeeringConnectionTypes.VpcPeeringConnectionOptions Create()
    {
        var vpcPeeringConnectionOptionsResult = CreateVpcPeeringConnectionOptions();
        factoryAction?.Invoke(vpcPeeringConnectionOptionsResult);

        return vpcPeeringConnectionOptionsResult;
    }

    private Humidifier.EC2.VPCPeeringConnectionTypes.VpcPeeringConnectionOptions CreateVpcPeeringConnectionOptions()
    {
        var vpcPeeringConnectionOptionsResult = new Humidifier.EC2.VPCPeeringConnectionTypes.VpcPeeringConnectionOptions();

        return vpcPeeringConnectionOptionsResult;
    }

} // End Of Class

public static class InnerVPCPeeringConnectionVpcPeeringConnectionOptionsFactoryExtensions
{
}
