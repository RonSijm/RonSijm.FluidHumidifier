// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerScoringConfigurationFailureModeAssessmentRecencyFactory(Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeAssessmentRecency> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeAssessmentRecency>
{

    protected override Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeAssessmentRecency Create()
    {
        var failureModeAssessmentRecencyResult = CreateFailureModeAssessmentRecency();
        factoryAction?.Invoke(failureModeAssessmentRecencyResult);

        return failureModeAssessmentRecencyResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeAssessmentRecency CreateFailureModeAssessmentRecency()
    {
        var failureModeAssessmentRecencyResult = new Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeAssessmentRecency();

        return failureModeAssessmentRecencyResult;
    }

} // End Of Class

public static class InnerScoringConfigurationFailureModeAssessmentRecencyFactoryExtensions
{
}
