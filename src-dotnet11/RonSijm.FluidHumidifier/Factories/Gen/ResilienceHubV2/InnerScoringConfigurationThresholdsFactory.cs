// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerScoringConfigurationThresholdsFactory(Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds>
{

    protected override Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds Create()
    {
        var thresholdsResult = CreateThresholds();
        factoryAction?.Invoke(thresholdsResult);

        return thresholdsResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds CreateThresholds()
    {
        var thresholdsResult = new Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds();

        return thresholdsResult;
    }

} // End Of Class

public static class InnerScoringConfigurationThresholdsFactoryExtensions
{
}
