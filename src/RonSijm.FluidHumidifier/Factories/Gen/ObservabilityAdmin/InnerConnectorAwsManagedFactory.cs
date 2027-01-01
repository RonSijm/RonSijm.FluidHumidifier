// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerConnectorAwsManagedFactory(Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AwsManaged> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.ConnectorTypes.AwsManaged>
{

    protected override Humidifier.ObservabilityAdmin.ConnectorTypes.AwsManaged Create()
    {
        var awsManagedResult = CreateAwsManaged();
        factoryAction?.Invoke(awsManagedResult);

        return awsManagedResult;
    }

    private Humidifier.ObservabilityAdmin.ConnectorTypes.AwsManaged CreateAwsManaged()
    {
        var awsManagedResult = new Humidifier.ObservabilityAdmin.ConnectorTypes.AwsManaged();

        return awsManagedResult;
    }

} // End Of Class

public static class InnerConnectorAwsManagedFactoryExtensions
{
}
