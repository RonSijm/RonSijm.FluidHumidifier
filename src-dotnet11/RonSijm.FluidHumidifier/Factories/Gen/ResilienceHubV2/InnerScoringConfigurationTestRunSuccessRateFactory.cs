// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerScoringConfigurationTestRunSuccessRateFactory(Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate>
{

    protected override Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate Create()
    {
        var testRunSuccessRateResult = CreateTestRunSuccessRate();
        factoryAction?.Invoke(testRunSuccessRateResult);

        return testRunSuccessRateResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate CreateTestRunSuccessRate()
    {
        var testRunSuccessRateResult = new Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate();

        return testRunSuccessRateResult;
    }

} // End Of Class

public static class InnerScoringConfigurationTestRunSuccessRateFactoryExtensions
{
}
