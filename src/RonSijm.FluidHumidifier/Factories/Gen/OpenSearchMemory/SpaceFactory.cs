// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.OpenSearchMemory;

public class SpaceFactory(string resourceName = null, Action<Humidifier.OpenSearchMemory.Space> factoryAction = null) : ResourceFactory<Humidifier.OpenSearchMemory.Space>(resourceName)
{

    internal List<InnerSpaceMemoryStrategyFactory> MemoryStrategiesFactories { get; set; } = [];

    internal InnerSpaceEncryptionConfigurationFactory EncryptionConfigurationFactory { get; set; }

    protected override Humidifier.OpenSearchMemory.Space Create()
    {
        var spaceResult = CreateSpace();
        factoryAction?.Invoke(spaceResult);

        return spaceResult;
    }

    private Humidifier.OpenSearchMemory.Space CreateSpace()
    {
        var spaceResult = new Humidifier.OpenSearchMemory.Space
        {
            GivenName = InputResourceName,
        };

        return spaceResult;
    }
    public override void CreateChildren(Humidifier.OpenSearchMemory.Space result)
    {
        base.CreateChildren(result);

        result.MemoryStrategies = MemoryStrategiesFactories.Any() ? MemoryStrategiesFactories.Select(x => x.Build()).ToList() : null;
        result.EncryptionConfiguration ??= EncryptionConfigurationFactory?.Build();
    }

} // End Of Class

public static class SpaceFactoryExtensions
{
    public static CombinedResult<SpaceFactory, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies(this SpaceFactory parentFactory, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null)
    {
        var factory = new InnerSpaceMemoryStrategyFactory(subFactoryAction);
        parentFactory.MemoryStrategiesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<SpaceFactory, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration(this SpaceFactory parentFactory, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null)
    {
        parentFactory.EncryptionConfigurationFactory = new InnerSpaceEncryptionConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EncryptionConfigurationFactory);
    }

    public static CombinedResult<SpaceFactory, T1, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1>(this CombinedResult<SpaceFactory, T1> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1>(this CombinedResult<T1, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SpaceFactory, T1, T2, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2>(this CombinedResult<SpaceFactory, T1, T2> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, T2, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2>(this CombinedResult<T1, SpaceFactory, T2> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SpaceFactory, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2>(this CombinedResult<T1, T2, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SpaceFactory, T1, T2, T3, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3>(this CombinedResult<SpaceFactory, T1, T2, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, T2, T3, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3>(this CombinedResult<T1, SpaceFactory, T2, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SpaceFactory, T3, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3>(this CombinedResult<T1, T2, SpaceFactory, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SpaceFactory, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3>(this CombinedResult<T1, T2, T3, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SpaceFactory, T1, T2, T3, T4, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3, T4>(this CombinedResult<SpaceFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, T2, T3, T4, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3, T4>(this CombinedResult<T1, SpaceFactory, T2, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SpaceFactory, T3, T4, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3, T4>(this CombinedResult<T1, T2, SpaceFactory, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SpaceFactory, T4, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SpaceFactory, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SpaceFactory, InnerSpaceMemoryStrategyFactory> WithMemoryStrategies<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMemoryStrategies(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<SpaceFactory, T1, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1>(this CombinedResult<SpaceFactory, T1> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1>(this CombinedResult<T1, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SpaceFactory, T1, T2, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2>(this CombinedResult<SpaceFactory, T1, T2> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, T2, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2>(this CombinedResult<T1, SpaceFactory, T2> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SpaceFactory, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2>(this CombinedResult<T1, T2, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SpaceFactory, T1, T2, T3, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<SpaceFactory, T1, T2, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, T2, T3, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<T1, SpaceFactory, T2, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SpaceFactory, T3, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, SpaceFactory, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SpaceFactory, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SpaceFactory, T1, T2, T3, T4, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<SpaceFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SpaceFactory, T2, T3, T4, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, SpaceFactory, T2, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SpaceFactory, T3, T4, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, SpaceFactory, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SpaceFactory, T4, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SpaceFactory, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SpaceFactory, InnerSpaceEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SpaceFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T5, subFactoryAction).T2);
}
