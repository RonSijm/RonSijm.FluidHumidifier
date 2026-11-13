// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DevOpsAgent;

public class InnerAssociationAutomatedTestingCapabilityConfigurationFactory(Action<Humidifier.DevOpsAgent.AssociationTypes.AutomatedTestingCapabilityConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.DevOpsAgent.AssociationTypes.AutomatedTestingCapabilityConfiguration>
{

    protected override Humidifier.DevOpsAgent.AssociationTypes.AutomatedTestingCapabilityConfiguration Create()
    {
        var automatedTestingCapabilityConfigurationResult = CreateAutomatedTestingCapabilityConfiguration();
        factoryAction?.Invoke(automatedTestingCapabilityConfigurationResult);

        return automatedTestingCapabilityConfigurationResult;
    }

    private Humidifier.DevOpsAgent.AssociationTypes.AutomatedTestingCapabilityConfiguration CreateAutomatedTestingCapabilityConfiguration()
    {
        var automatedTestingCapabilityConfigurationResult = new Humidifier.DevOpsAgent.AssociationTypes.AutomatedTestingCapabilityConfiguration();

        return automatedTestingCapabilityConfigurationResult;
    }

} // End Of Class

public static class InnerAssociationAutomatedTestingCapabilityConfigurationFactoryExtensions
{
}
