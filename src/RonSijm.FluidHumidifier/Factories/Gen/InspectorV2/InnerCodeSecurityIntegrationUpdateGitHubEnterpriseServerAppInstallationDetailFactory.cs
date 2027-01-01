// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.InspectorV2;

public class InnerCodeSecurityIntegrationUpdateGitHubEnterpriseServerAppInstallationDetailFactory(Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubEnterpriseServerAppInstallationDetail> factoryAction = null) : SubResourceFactory<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubEnterpriseServerAppInstallationDetail>
{

    protected override Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubEnterpriseServerAppInstallationDetail Create()
    {
        var updateGitHubEnterpriseServerAppInstallationDetailResult = CreateUpdateGitHubEnterpriseServerAppInstallationDetail();
        factoryAction?.Invoke(updateGitHubEnterpriseServerAppInstallationDetailResult);

        return updateGitHubEnterpriseServerAppInstallationDetailResult;
    }

    private Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubEnterpriseServerAppInstallationDetail CreateUpdateGitHubEnterpriseServerAppInstallationDetail()
    {
        var updateGitHubEnterpriseServerAppInstallationDetailResult = new Humidifier.InspectorV2.CodeSecurityIntegrationTypes.UpdateGitHubEnterpriseServerAppInstallationDetail();

        return updateGitHubEnterpriseServerAppInstallationDetailResult;
    }

} // End Of Class

public static class InnerCodeSecurityIntegrationUpdateGitHubEnterpriseServerAppInstallationDetailFactoryExtensions
{
}
