// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerScoringConfigurationFailureModeFindingSeverityFactory(Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingSeverity> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingSeverity>
{

    protected override Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingSeverity Create()
    {
        var failureModeFindingSeverityResult = CreateFailureModeFindingSeverity();
        factoryAction?.Invoke(failureModeFindingSeverityResult);

        return failureModeFindingSeverityResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingSeverity CreateFailureModeFindingSeverity()
    {
        var failureModeFindingSeverityResult = new Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingSeverity();

        return failureModeFindingSeverityResult;
    }

} // End Of Class

public static class InnerScoringConfigurationFailureModeFindingSeverityFactoryExtensions
{
}
