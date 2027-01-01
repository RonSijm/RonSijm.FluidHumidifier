// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory(Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationProfilesConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationProfilesConfiguration>
{

    internal InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory BackupConfigurationFactory { get; set; }

    protected override Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationProfilesConfiguration Create()
    {
        var destinationProfilesConfigurationResult = CreateDestinationProfilesConfiguration();
        factoryAction?.Invoke(destinationProfilesConfigurationResult);

        return destinationProfilesConfigurationResult;
    }

    private Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationProfilesConfiguration CreateDestinationProfilesConfiguration()
    {
        var destinationProfilesConfigurationResult = new Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationProfilesConfiguration();

        return destinationProfilesConfigurationResult;
    }
    public override void CreateChildren(Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.DestinationProfilesConfiguration result)
    {
        base.CreateChildren(result);

        result.BackupConfiguration ??= BackupConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactoryExtensions
{
    public static CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration(this InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory parentFactory, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null)
    {
        parentFactory.BackupConfigurationFactory = new InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.BackupConfigurationFactory);
    }

    public static CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1>(this CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1>(this CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1, T2, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2>(this CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T2, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2>(this CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1, T2, T3, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3>(this CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T2, T3, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T3, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1, T2, T3, T4, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T2, T3, T4, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T3, T4, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T4, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory, InnerOrganizationCentralizationRuleProfilesBackupConfigurationFactory> WithBackupConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerOrganizationCentralizationRuleDestinationProfilesConfigurationFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.OrganizationCentralizationRuleTypes.ProfilesBackupConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBackupConfiguration(combinedResult.T5, subFactoryAction).T2);
}
