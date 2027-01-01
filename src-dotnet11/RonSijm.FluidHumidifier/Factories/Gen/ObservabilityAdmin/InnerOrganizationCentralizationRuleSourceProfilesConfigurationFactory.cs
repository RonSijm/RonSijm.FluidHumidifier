// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerOrganizationCentralizationRuleSourceProfilesConfigurationFactory(Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceProfilesConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceProfilesConfiguration>
{

    protected override Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceProfilesConfiguration Create()
    {
        var sourceProfilesConfigurationResult = CreateSourceProfilesConfiguration();
        factoryAction?.Invoke(sourceProfilesConfigurationResult);

        return sourceProfilesConfigurationResult;
    }

    private Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceProfilesConfiguration CreateSourceProfilesConfiguration()
    {
        var sourceProfilesConfigurationResult = new Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.SourceProfilesConfiguration();

        return sourceProfilesConfigurationResult;
    }

} // End Of Class

public static class InnerOrganizationCentralizationRuleSourceProfilesConfigurationFactoryExtensions
{
}
