// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.WellArchitected;

public class AgentProfilePolicyFactory(string resourceName = null, Action<Humidifier.WellArchitected.AgentProfilePolicy> factoryAction = null) : ResourceFactory<Humidifier.WellArchitected.AgentProfilePolicy>(resourceName)
{

    protected override Humidifier.WellArchitected.AgentProfilePolicy Create()
    {
        var agentProfilePolicyResult = CreateAgentProfilePolicy();
        factoryAction?.Invoke(agentProfilePolicyResult);

        return agentProfilePolicyResult;
    }

    private Humidifier.WellArchitected.AgentProfilePolicy CreateAgentProfilePolicy()
    {
        var agentProfilePolicyResult = new Humidifier.WellArchitected.AgentProfilePolicy
        {
            GivenName = InputResourceName,
        };

        return agentProfilePolicyResult;
    }

} // End Of Class

public static class AgentProfilePolicyFactoryExtensions
{
}
