// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseCustomerContactFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.CustomerContact> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.CustomerContact>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.CustomerContact Create()
    {
        var customerContactResult = CreateCustomerContact();
        factoryAction?.Invoke(customerContactResult);

        return customerContactResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.CustomerContact CreateCustomerContact()
    {
        var customerContactResult = new Humidifier.ODB.AutonomousDatabaseTypes.CustomerContact();

        return customerContactResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseCustomerContactFactoryExtensions
{
}
