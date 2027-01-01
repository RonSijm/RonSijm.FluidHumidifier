// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.InspectorV2;

public class InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory(Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration>
{

    protected override Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration Create()
    {
        var codeSecurityIntegrationVpcConfigurationResult = CreateCodeSecurityIntegrationVpcConfiguration();
        factoryAction?.Invoke(codeSecurityIntegrationVpcConfigurationResult);

        return codeSecurityIntegrationVpcConfigurationResult;
    }

    private Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration CreateCodeSecurityIntegrationVpcConfiguration()
    {
        var codeSecurityIntegrationVpcConfigurationResult = new Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration();

        return codeSecurityIntegrationVpcConfigurationResult;
    }

} // End Of Class

public static class InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactoryExtensions
{
}
