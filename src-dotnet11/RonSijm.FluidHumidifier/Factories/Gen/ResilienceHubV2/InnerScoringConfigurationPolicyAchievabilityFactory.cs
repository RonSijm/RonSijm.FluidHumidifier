// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerScoringConfigurationPolicyAchievabilityFactory(Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.PolicyAchievability> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.PolicyAchievability>
{

    protected override Humidifier.ResilienceHubV2.ScoringConfigurationTypes.PolicyAchievability Create()
    {
        var policyAchievabilityResult = CreatePolicyAchievability();
        factoryAction?.Invoke(policyAchievabilityResult);

        return policyAchievabilityResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfigurationTypes.PolicyAchievability CreatePolicyAchievability()
    {
        var policyAchievabilityResult = new Humidifier.ResilienceHubV2.ScoringConfigurationTypes.PolicyAchievability();

        return policyAchievabilityResult;
    }

} // End Of Class

public static class InnerScoringConfigurationPolicyAchievabilityFactoryExtensions
{
}
