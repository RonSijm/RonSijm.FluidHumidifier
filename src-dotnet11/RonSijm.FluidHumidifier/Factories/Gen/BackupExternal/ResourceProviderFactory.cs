// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class ResourceProviderFactory(string resourceName = null, Action<Humidifier.BackupExternal.ResourceProvider> factoryAction = null) : ResourceFactory<Humidifier.BackupExternal.ResourceProvider>(resourceName)
{

    internal InnerResourceProviderResourceTargetConfigurationsFactory TargetConfigurationFactory { get; set; }

    internal InnerResourceProviderResourceProviderConfigurationFactory ProviderConfigurationFactory { get; set; }

    protected override Humidifier.BackupExternal.ResourceProvider Create()
    {
        var resourceProviderResult = CreateResourceProvider();
        factoryAction?.Invoke(resourceProviderResult);

        return resourceProviderResult;
    }

    private Humidifier.BackupExternal.ResourceProvider CreateResourceProvider()
    {
        var resourceProviderResult = new Humidifier.BackupExternal.ResourceProvider
        {
            GivenName = InputResourceName,
        };

        return resourceProviderResult;
    }
    public override void CreateChildren(Humidifier.BackupExternal.ResourceProvider result)
    {
        base.CreateChildren(result);

        result.TargetConfiguration ??= TargetConfigurationFactory?.Build();
        result.ProviderConfiguration ??= ProviderConfigurationFactory?.Build();
    }

} // End Of Class

public static class ResourceProviderFactoryExtensions
{
    public static CombinedResult<ResourceProviderFactory, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration(this ResourceProviderFactory parentFactory, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null)
    {
        parentFactory.TargetConfigurationFactory = new InnerResourceProviderResourceTargetConfigurationsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetConfigurationFactory);
    }

    public static CombinedResult<ResourceProviderFactory, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration(this ResourceProviderFactory parentFactory, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null)
    {
        parentFactory.ProviderConfigurationFactory = new InnerResourceProviderResourceProviderConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ProviderConfigurationFactory);
    }

    public static CombinedResult<ResourceProviderFactory, T1, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1>(this CombinedResult<ResourceProviderFactory, T1> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1>(this CombinedResult<T1, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ResourceProviderFactory, T1, T2, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2>(this CombinedResult<ResourceProviderFactory, T1, T2> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, T2, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2>(this CombinedResult<T1, ResourceProviderFactory, T2> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceProviderFactory, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2>(this CombinedResult<T1, T2, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ResourceProviderFactory, T1, T2, T3, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<ResourceProviderFactory, T1, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, T2, T3, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<T1, ResourceProviderFactory, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceProviderFactory, T3, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, ResourceProviderFactory, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ResourceProviderFactory, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ResourceProviderFactory, T1, T2, T3, T4, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<ResourceProviderFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, T2, T3, T4, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, ResourceProviderFactory, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceProviderFactory, T3, T4, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, ResourceProviderFactory, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ResourceProviderFactory, T4, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ResourceProviderFactory, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ResourceProviderFactory, InnerResourceProviderResourceTargetConfigurationsFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceTargetConfigurations> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ResourceProviderFactory, T1, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1>(this CombinedResult<ResourceProviderFactory, T1> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1>(this CombinedResult<T1, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ResourceProviderFactory, T1, T2, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2>(this CombinedResult<ResourceProviderFactory, T1, T2> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, T2, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2>(this CombinedResult<T1, ResourceProviderFactory, T2> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceProviderFactory, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2>(this CombinedResult<T1, T2, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ResourceProviderFactory, T1, T2, T3, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3>(this CombinedResult<ResourceProviderFactory, T1, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, T2, T3, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3>(this CombinedResult<T1, ResourceProviderFactory, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceProviderFactory, T3, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, ResourceProviderFactory, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ResourceProviderFactory, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ResourceProviderFactory, T1, T2, T3, T4, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3, T4>(this CombinedResult<ResourceProviderFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceProviderFactory, T2, T3, T4, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, ResourceProviderFactory, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceProviderFactory, T3, T4, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, ResourceProviderFactory, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ResourceProviderFactory, T4, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ResourceProviderFactory, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ResourceProviderFactory, InnerResourceProviderResourceProviderConfigurationFactory> WithProviderConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ResourceProviderFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceProviderTypes.ResourceProviderConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithProviderConfiguration(combinedResult.T5, subFactoryAction).T2);
}
