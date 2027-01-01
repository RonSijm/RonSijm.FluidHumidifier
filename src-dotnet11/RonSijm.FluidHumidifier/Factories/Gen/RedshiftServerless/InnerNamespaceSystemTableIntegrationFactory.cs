// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RedshiftServerless;

public class InnerNamespaceSystemTableIntegrationFactory(Action<Humidifier.RedshiftServerless.NamespaceTypes.SystemTableIntegration> factoryAction = null) : SubResourceFactory<Humidifier.RedshiftServerless.NamespaceTypes.SystemTableIntegration>
{

    protected override Humidifier.RedshiftServerless.NamespaceTypes.SystemTableIntegration Create()
    {
        var systemTableIntegrationResult = CreateSystemTableIntegration();
        factoryAction?.Invoke(systemTableIntegrationResult);

        return systemTableIntegrationResult;
    }

    private Humidifier.RedshiftServerless.NamespaceTypes.SystemTableIntegration CreateSystemTableIntegration()
    {
        var systemTableIntegrationResult = new Humidifier.RedshiftServerless.NamespaceTypes.SystemTableIntegration();

        return systemTableIntegrationResult;
    }

} // End Of Class

public static class InnerNamespaceSystemTableIntegrationFactoryExtensions
{
}
