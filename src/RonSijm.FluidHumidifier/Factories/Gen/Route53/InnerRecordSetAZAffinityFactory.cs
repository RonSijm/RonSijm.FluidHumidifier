// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53;

public class InnerRecordSetAZAffinityFactory(Action<Humidifier.Route53.RecordSetTypes.AZAffinity> factoryAction = null) : SubResourceFactory<Humidifier.Route53.RecordSetTypes.AZAffinity>
{

    protected override Humidifier.Route53.RecordSetTypes.AZAffinity Create()
    {
        var aZAffinityResult = CreateAZAffinity();
        factoryAction?.Invoke(aZAffinityResult);

        return aZAffinityResult;
    }

    private Humidifier.Route53.RecordSetTypes.AZAffinity CreateAZAffinity()
    {
        var aZAffinityResult = new Humidifier.Route53.RecordSetTypes.AZAffinity();

        return aZAffinityResult;
    }

} // End Of Class

public static class InnerRecordSetAZAffinityFactoryExtensions
{
}
