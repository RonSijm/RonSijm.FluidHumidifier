// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.InspectorV2;

public class InnerCodeSecurityIntegrationGitHubEnterpriseServerAppRegistrationDetailFactory(Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.GitHubEnterpriseServerAppRegistrationDetail> factoryAction = null) : SubResourceFactory<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.GitHubEnterpriseServerAppRegistrationDetail>
{

    protected override Humidifier.InspectorV2.CodeSecurityIntegrationTypes.GitHubEnterpriseServerAppRegistrationDetail Create()
    {
        var gitHubEnterpriseServerAppRegistrationDetailResult = CreateGitHubEnterpriseServerAppRegistrationDetail();
        factoryAction?.Invoke(gitHubEnterpriseServerAppRegistrationDetailResult);

        return gitHubEnterpriseServerAppRegistrationDetailResult;
    }

    private Humidifier.InspectorV2.CodeSecurityIntegrationTypes.GitHubEnterpriseServerAppRegistrationDetail CreateGitHubEnterpriseServerAppRegistrationDetail()
    {
        var gitHubEnterpriseServerAppRegistrationDetailResult = new Humidifier.InspectorV2.CodeSecurityIntegrationTypes.GitHubEnterpriseServerAppRegistrationDetail();

        return gitHubEnterpriseServerAppRegistrationDetailResult;
    }

} // End Of Class

public static class InnerCodeSecurityIntegrationGitHubEnterpriseServerAppRegistrationDetailFactoryExtensions
{
}
