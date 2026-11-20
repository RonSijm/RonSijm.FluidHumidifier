// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class InnerFcaPolicyCidrRangeSpecificationsFactory(Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> factoryAction = null) : SubResourceFactory<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications>
{

    protected override Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications Create()
    {
        var cidrRangeSpecificationsResult = CreateCidrRangeSpecifications();
        factoryAction?.Invoke(cidrRangeSpecificationsResult);

        return cidrRangeSpecificationsResult;
    }

    private Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications CreateCidrRangeSpecifications()
    {
        var cidrRangeSpecificationsResult = new Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications();

        return cidrRangeSpecificationsResult;
    }

} // End Of Class

public static class InnerFcaPolicyCidrRangeSpecificationsFactoryExtensions
{
}
