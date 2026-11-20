// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AppStream;

public class InnerImageBuilderAgentAccessConfigFactory(Action<Humidifier.AppStream.ImageBuilderTypes.AgentAccessConfig> factoryAction = null) : SubResourceFactory<Humidifier.AppStream.ImageBuilderTypes.AgentAccessConfig>
{

    protected override Humidifier.AppStream.ImageBuilderTypes.AgentAccessConfig Create()
    {
        var agentAccessConfigResult = CreateAgentAccessConfig();
        factoryAction?.Invoke(agentAccessConfigResult);

        return agentAccessConfigResult;
    }

    private Humidifier.AppStream.ImageBuilderTypes.AgentAccessConfig CreateAgentAccessConfig()
    {
        var agentAccessConfigResult = new Humidifier.AppStream.ImageBuilderTypes.AgentAccessConfig();

        return agentAccessConfigResult;
    }

} // End Of Class

public static class InnerImageBuilderAgentAccessConfigFactoryExtensions
{
}
