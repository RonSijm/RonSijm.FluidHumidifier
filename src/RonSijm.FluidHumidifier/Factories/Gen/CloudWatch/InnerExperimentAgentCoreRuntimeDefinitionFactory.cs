// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerExperimentAgentCoreRuntimeDefinitionFactory(Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition>
{

    protected override Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition Create()
    {
        var agentCoreRuntimeDefinitionResult = CreateAgentCoreRuntimeDefinition();
        factoryAction?.Invoke(agentCoreRuntimeDefinitionResult);

        return agentCoreRuntimeDefinitionResult;
    }

    private Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition CreateAgentCoreRuntimeDefinition()
    {
        var agentCoreRuntimeDefinitionResult = new Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition();

        return agentCoreRuntimeDefinitionResult;
    }

} // End Of Class

public static class InnerExperimentAgentCoreRuntimeDefinitionFactoryExtensions
{
}
