// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class ResourceTargetFactory(string resourceName = null, Action<Humidifier.BackupExternal.ResourceTarget> factoryAction = null) : ResourceFactory<Humidifier.BackupExternal.ResourceTarget>(resourceName)
{

    internal InnerResourceTargetResourceTargetConfigurationFactory TargetConfigurationFactory { get; set; }

    protected override Humidifier.BackupExternal.ResourceTarget Create()
    {
        var resourceTargetResult = CreateResourceTarget();
        factoryAction?.Invoke(resourceTargetResult);

        return resourceTargetResult;
    }

    private Humidifier.BackupExternal.ResourceTarget CreateResourceTarget()
    {
        var resourceTargetResult = new Humidifier.BackupExternal.ResourceTarget
        {
            GivenName = InputResourceName,
        };

        return resourceTargetResult;
    }
    public override void CreateChildren(Humidifier.BackupExternal.ResourceTarget result)
    {
        base.CreateChildren(result);

        result.TargetConfiguration ??= TargetConfigurationFactory?.Build();
    }

} // End Of Class

public static class ResourceTargetFactoryExtensions
{
    public static CombinedResult<ResourceTargetFactory, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration(this ResourceTargetFactory parentFactory, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null)
    {
        parentFactory.TargetConfigurationFactory = new InnerResourceTargetResourceTargetConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetConfigurationFactory);
    }

    public static CombinedResult<ResourceTargetFactory, T1, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1>(this CombinedResult<ResourceTargetFactory, T1> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceTargetFactory, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1>(this CombinedResult<T1, ResourceTargetFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ResourceTargetFactory, T1, T2, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2>(this CombinedResult<ResourceTargetFactory, T1, T2> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceTargetFactory, T2, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2>(this CombinedResult<T1, ResourceTargetFactory, T2> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceTargetFactory, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2>(this CombinedResult<T1, T2, ResourceTargetFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ResourceTargetFactory, T1, T2, T3, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<ResourceTargetFactory, T1, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceTargetFactory, T2, T3, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<T1, ResourceTargetFactory, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceTargetFactory, T3, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, ResourceTargetFactory, T3> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ResourceTargetFactory, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, ResourceTargetFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ResourceTargetFactory, T1, T2, T3, T4, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<ResourceTargetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ResourceTargetFactory, T2, T3, T4, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, ResourceTargetFactory, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ResourceTargetFactory, T3, T4, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, ResourceTargetFactory, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ResourceTargetFactory, T4, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ResourceTargetFactory, T4> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ResourceTargetFactory, InnerResourceTargetResourceTargetConfigurationFactory> WithTargetConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ResourceTargetFactory> combinedResult, Action<Humidifier.BackupExternal.ResourceTargetTypes.ResourceTargetConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetConfiguration(combinedResult.T5, subFactoryAction).T2);
}
