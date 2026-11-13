// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.WellArchitected;

public class AgentOrganizationalProfileFactory(string resourceName = null, Action<Humidifier.WellArchitected.AgentOrganizationalProfile> factoryAction = null) : ResourceFactory<Humidifier.WellArchitected.AgentOrganizationalProfile>(resourceName)
{

    protected override Humidifier.WellArchitected.AgentOrganizationalProfile Create()
    {
        var agentOrganizationalProfileResult = CreateAgentOrganizationalProfile();
        factoryAction?.Invoke(agentOrganizationalProfileResult);

        return agentOrganizationalProfileResult;
    }

    private Humidifier.WellArchitected.AgentOrganizationalProfile CreateAgentOrganizationalProfile()
    {
        var agentOrganizationalProfileResult = new Humidifier.WellArchitected.AgentOrganizationalProfile
        {
            GivenName = InputResourceName,
        };

        return agentOrganizationalProfileResult;
    }

} // End Of Class

public static class AgentOrganizationalProfileFactoryExtensions
{
}
