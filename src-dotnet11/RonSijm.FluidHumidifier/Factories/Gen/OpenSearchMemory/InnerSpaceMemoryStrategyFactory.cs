// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.OpenSearchMemory;

public class InnerSpaceMemoryStrategyFactory(Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy> factoryAction = null) : SubResourceFactory<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy>
{

    internal InnerSpaceMemoryStrategyConfigurationFactory ConfigurationFactory { get; set; }

    protected override Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy Create()
    {
        var memoryStrategyResult = CreateMemoryStrategy();
        factoryAction?.Invoke(memoryStrategyResult);

        return memoryStrategyResult;
    }

    private Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy CreateMemoryStrategy()
    {
        var memoryStrategyResult = new Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy();

        return memoryStrategyResult;
    }
    public override void CreateChildren(Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategy result)
    {
        base.CreateChildren(result);

        result.Configuration ??= ConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerSpaceMemoryStrategyFactoryExtensions
{
    public static CombinedResult<InnerSpaceMemoryStrategyFactory, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration(this InnerSpaceMemoryStrategyFactory parentFactory, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null)
    {
        parentFactory.ConfigurationFactory = new InnerSpaceMemoryStrategyConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ConfigurationFactory);
    }

    public static CombinedResult<InnerSpaceMemoryStrategyFactory, T1, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1>(this CombinedResult<InnerSpaceMemoryStrategyFactory, T1> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSpaceMemoryStrategyFactory, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1>(this CombinedResult<T1, InnerSpaceMemoryStrategyFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerSpaceMemoryStrategyFactory, T1, T2, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2>(this CombinedResult<InnerSpaceMemoryStrategyFactory, T1, T2> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSpaceMemoryStrategyFactory, T2, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2>(this CombinedResult<T1, InnerSpaceMemoryStrategyFactory, T2> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerSpaceMemoryStrategyFactory, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerSpaceMemoryStrategyFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerSpaceMemoryStrategyFactory, T1, T2, T3, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3>(this CombinedResult<InnerSpaceMemoryStrategyFactory, T1, T2, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSpaceMemoryStrategyFactory, T2, T3, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerSpaceMemoryStrategyFactory, T2, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerSpaceMemoryStrategyFactory, T3, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerSpaceMemoryStrategyFactory, T3> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerSpaceMemoryStrategyFactory, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerSpaceMemoryStrategyFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerSpaceMemoryStrategyFactory, T1, T2, T3, T4, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerSpaceMemoryStrategyFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSpaceMemoryStrategyFactory, T2, T3, T4, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerSpaceMemoryStrategyFactory, T2, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerSpaceMemoryStrategyFactory, T3, T4, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerSpaceMemoryStrategyFactory, T3, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerSpaceMemoryStrategyFactory, T4, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerSpaceMemoryStrategyFactory, T4> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerSpaceMemoryStrategyFactory, InnerSpaceMemoryStrategyConfigurationFactory> WithConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerSpaceMemoryStrategyFactory> combinedResult, Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfiguration(combinedResult.T5, subFactoryAction).T2);
}
