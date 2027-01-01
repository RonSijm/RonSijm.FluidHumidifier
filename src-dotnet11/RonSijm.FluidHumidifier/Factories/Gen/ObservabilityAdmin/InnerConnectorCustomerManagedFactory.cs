// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerConnectorCustomerManagedFactory(Action<Humidifier.ObservabilityAdmin.ConnectorTypes.CustomerManaged> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.ConnectorTypes.CustomerManaged>
{

    protected override Humidifier.ObservabilityAdmin.ConnectorTypes.CustomerManaged Create()
    {
        var customerManagedResult = CreateCustomerManaged();
        factoryAction?.Invoke(customerManagedResult);

        return customerManagedResult;
    }

    private Humidifier.ObservabilityAdmin.ConnectorTypes.CustomerManaged CreateCustomerManaged()
    {
        var customerManagedResult = new Humidifier.ObservabilityAdmin.ConnectorTypes.CustomerManaged();

        return customerManagedResult;
    }

} // End Of Class

public static class InnerConnectorCustomerManagedFactoryExtensions
{
}
