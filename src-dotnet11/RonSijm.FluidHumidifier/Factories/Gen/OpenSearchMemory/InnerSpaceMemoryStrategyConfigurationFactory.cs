// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.OpenSearchMemory;

public class InnerSpaceMemoryStrategyConfigurationFactory(Action<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration>
{

    protected override Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration Create()
    {
        var memoryStrategyConfigurationResult = CreateMemoryStrategyConfiguration();
        factoryAction?.Invoke(memoryStrategyConfigurationResult);

        return memoryStrategyConfigurationResult;
    }

    private Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration CreateMemoryStrategyConfiguration()
    {
        var memoryStrategyConfigurationResult = new Humidifier.OpenSearchMemory.SpaceTypes.MemoryStrategyConfiguration();

        return memoryStrategyConfigurationResult;
    }

} // End Of Class

public static class InnerSpaceMemoryStrategyConfigurationFactoryExtensions
{
}
