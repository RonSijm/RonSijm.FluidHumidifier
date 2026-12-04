// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MGN;

public class InnerNetworkMigrationDefinitionCidrMappingFactory(Action<Humidifier.MGN.NetworkMigrationDefinitionTypes.CidrMapping> factoryAction = null) : SubResourceFactory<Humidifier.MGN.NetworkMigrationDefinitionTypes.CidrMapping>
{

    protected override Humidifier.MGN.NetworkMigrationDefinitionTypes.CidrMapping Create()
    {
        var cidrMappingResult = CreateCidrMapping();
        factoryAction?.Invoke(cidrMappingResult);

        return cidrMappingResult;
    }

    private Humidifier.MGN.NetworkMigrationDefinitionTypes.CidrMapping CreateCidrMapping()
    {
        var cidrMappingResult = new Humidifier.MGN.NetworkMigrationDefinitionTypes.CidrMapping();

        return cidrMappingResult;
    }

} // End Of Class

public static class InnerNetworkMigrationDefinitionCidrMappingFactoryExtensions
{
}
