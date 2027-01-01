// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerScoringConfigurationFailureModeFindingResolutionRateFactory(Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingResolutionRate> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingResolutionRate>
{

    protected override Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingResolutionRate Create()
    {
        var failureModeFindingResolutionRateResult = CreateFailureModeFindingResolutionRate();
        factoryAction?.Invoke(failureModeFindingResolutionRateResult);

        return failureModeFindingResolutionRateResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingResolutionRate CreateFailureModeFindingResolutionRate()
    {
        var failureModeFindingResolutionRateResult = new Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingResolutionRate();

        return failureModeFindingResolutionRateResult;
    }

} // End Of Class

public static class InnerScoringConfigurationFailureModeFindingResolutionRateFactoryExtensions
{
}
