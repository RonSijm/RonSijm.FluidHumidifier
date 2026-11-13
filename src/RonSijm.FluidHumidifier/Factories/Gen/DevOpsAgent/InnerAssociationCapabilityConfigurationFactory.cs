// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DevOpsAgent;

public class InnerAssociationCapabilityConfigurationFactory(Action<Humidifier.DevOpsAgent.AssociationTypes.CapabilityConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.DevOpsAgent.AssociationTypes.CapabilityConfiguration>
{

    protected override Humidifier.DevOpsAgent.AssociationTypes.CapabilityConfiguration Create()
    {
        var capabilityConfigurationResult = CreateCapabilityConfiguration();
        factoryAction?.Invoke(capabilityConfigurationResult);

        return capabilityConfigurationResult;
    }

    private Humidifier.DevOpsAgent.AssociationTypes.CapabilityConfiguration CreateCapabilityConfiguration()
    {
        var capabilityConfigurationResult = new Humidifier.DevOpsAgent.AssociationTypes.CapabilityConfiguration();

        return capabilityConfigurationResult;
    }

} // End Of Class

public static class InnerAssociationCapabilityConfigurationFactoryExtensions
{
}
