// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53;

public class RecordSetProtectionFactory(string resourceName = null, Action<Humidifier.Route53.RecordSetProtection> factoryAction = null) : ResourceFactory<Humidifier.Route53.RecordSetProtection>(resourceName)
{

    protected override Humidifier.Route53.RecordSetProtection Create()
    {
        var recordSetProtectionResult = CreateRecordSetProtection();
        factoryAction?.Invoke(recordSetProtectionResult);

        return recordSetProtectionResult;
    }

    private Humidifier.Route53.RecordSetProtection CreateRecordSetProtection()
    {
        var recordSetProtectionResult = new Humidifier.Route53.RecordSetProtection
        {
            GivenName = InputResourceName,
        };

        return recordSetProtectionResult;
    }

} // End Of Class

public static class RecordSetProtectionFactoryExtensions
{
}
