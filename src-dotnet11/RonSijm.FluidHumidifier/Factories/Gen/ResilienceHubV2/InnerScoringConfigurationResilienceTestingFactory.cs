// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerScoringConfigurationResilienceTestingFactory(Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.ResilienceTesting> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.ResilienceTesting>
{

    internal InnerScoringConfigurationTestRunSuccessRateFactory TestRunSuccessRateFactory { get; set; }

    protected override Humidifier.ResilienceHubV2.ScoringConfigurationTypes.ResilienceTesting Create()
    {
        var resilienceTestingResult = CreateResilienceTesting();
        factoryAction?.Invoke(resilienceTestingResult);

        return resilienceTestingResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfigurationTypes.ResilienceTesting CreateResilienceTesting()
    {
        var resilienceTestingResult = new Humidifier.ResilienceHubV2.ScoringConfigurationTypes.ResilienceTesting();

        return resilienceTestingResult;
    }
    public override void CreateChildren(Humidifier.ResilienceHubV2.ScoringConfigurationTypes.ResilienceTesting result)
    {
        base.CreateChildren(result);

        result.TestRunSuccessRate ??= TestRunSuccessRateFactory?.Build();
    }

} // End Of Class

public static class InnerScoringConfigurationResilienceTestingFactoryExtensions
{
    public static CombinedResult<InnerScoringConfigurationResilienceTestingFactory, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate(this InnerScoringConfigurationResilienceTestingFactory parentFactory, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null)
    {
        parentFactory.TestRunSuccessRateFactory = new InnerScoringConfigurationTestRunSuccessRateFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TestRunSuccessRateFactory);
    }

    public static CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1>(this CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1>(this CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1, T2, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2>(this CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1, T2> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory, T2, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2>(this CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory, T2> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerScoringConfigurationResilienceTestingFactory, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2>(this CombinedResult<T1, T2, InnerScoringConfigurationResilienceTestingFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1, T2, T3, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3>(this CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory, T2, T3, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3>(this CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerScoringConfigurationResilienceTestingFactory, T3, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3>(this CombinedResult<T1, T2, InnerScoringConfigurationResilienceTestingFactory, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerScoringConfigurationResilienceTestingFactory, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerScoringConfigurationResilienceTestingFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1, T2, T3, T4, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3, T4>(this CombinedResult<InnerScoringConfigurationResilienceTestingFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory, T2, T3, T4, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3, T4>(this CombinedResult<T1, InnerScoringConfigurationResilienceTestingFactory, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerScoringConfigurationResilienceTestingFactory, T3, T4, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerScoringConfigurationResilienceTestingFactory, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerScoringConfigurationResilienceTestingFactory, T4, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerScoringConfigurationResilienceTestingFactory, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerScoringConfigurationResilienceTestingFactory, InnerScoringConfigurationTestRunSuccessRateFactory> WithTestRunSuccessRate<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerScoringConfigurationResilienceTestingFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTestRunSuccessRate(combinedResult.T5, subFactoryAction).T2);
}
