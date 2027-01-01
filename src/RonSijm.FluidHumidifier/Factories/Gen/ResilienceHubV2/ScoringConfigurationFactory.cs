// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class ScoringConfigurationFactory(string resourceName = null, Action<Humidifier.ResilienceHubV2.ScoringConfiguration> factoryAction = null) : ResourceFactory<Humidifier.ResilienceHubV2.ScoringConfiguration>(resourceName)
{

    internal InnerScoringConfigurationThresholdsFactory ScoreThresholdsFactory { get; set; }

    internal InnerScoringConfigurationSignalsFactory SignalsFactory { get; set; }

    protected override Humidifier.ResilienceHubV2.ScoringConfiguration Create()
    {
        var scoringConfigurationResult = CreateScoringConfiguration();
        factoryAction?.Invoke(scoringConfigurationResult);

        return scoringConfigurationResult;
    }

    private Humidifier.ResilienceHubV2.ScoringConfiguration CreateScoringConfiguration()
    {
        var scoringConfigurationResult = new Humidifier.ResilienceHubV2.ScoringConfiguration
        {
            GivenName = InputResourceName,
        };

        return scoringConfigurationResult;
    }
    public override void CreateChildren(Humidifier.ResilienceHubV2.ScoringConfiguration result)
    {
        base.CreateChildren(result);

        result.ScoreThresholds ??= ScoreThresholdsFactory?.Build();
        result.Signals ??= SignalsFactory?.Build();
    }

} // End Of Class

public static class ScoringConfigurationFactoryExtensions
{
    public static CombinedResult<ScoringConfigurationFactory, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds(this ScoringConfigurationFactory parentFactory, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null)
    {
        parentFactory.ScoreThresholdsFactory = new InnerScoringConfigurationThresholdsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ScoreThresholdsFactory);
    }

    public static CombinedResult<ScoringConfigurationFactory, InnerScoringConfigurationSignalsFactory> WithSignals(this ScoringConfigurationFactory parentFactory, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null)
    {
        parentFactory.SignalsFactory = new InnerScoringConfigurationSignalsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SignalsFactory);
    }

    public static CombinedResult<ScoringConfigurationFactory, T1, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1>(this CombinedResult<ScoringConfigurationFactory, T1> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, WithScoreThresholds(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1>(this CombinedResult<T1, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, WithScoreThresholds(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ScoringConfigurationFactory, T1, T2, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2>(this CombinedResult<ScoringConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, T2, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2>(this CombinedResult<T1, ScoringConfigurationFactory, T2> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ScoringConfigurationFactory, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2>(this CombinedResult<T1, T2, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ScoringConfigurationFactory, T1, T2, T3, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3>(this CombinedResult<ScoringConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, T2, T3, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3>(this CombinedResult<T1, ScoringConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ScoringConfigurationFactory, T3, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3>(this CombinedResult<T1, T2, ScoringConfigurationFactory, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ScoringConfigurationFactory, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3>(this CombinedResult<T1, T2, T3, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ScoringConfigurationFactory, T1, T2, T3, T4, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3, T4>(this CombinedResult<ScoringConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, T2, T3, T4, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3, T4>(this CombinedResult<T1, ScoringConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ScoringConfigurationFactory, T3, T4, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3, T4>(this CombinedResult<T1, T2, ScoringConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ScoringConfigurationFactory, T4, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ScoringConfigurationFactory, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ScoringConfigurationFactory, InnerScoringConfigurationThresholdsFactory> WithScoreThresholds<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScoreThresholds(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ScoringConfigurationFactory, T1, InnerScoringConfigurationSignalsFactory> WithSignals<T1>(this CombinedResult<ScoringConfigurationFactory, T1> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, WithSignals(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, InnerScoringConfigurationSignalsFactory> WithSignals<T1>(this CombinedResult<T1, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, WithSignals(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ScoringConfigurationFactory, T1, T2, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2>(this CombinedResult<ScoringConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, T2, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2>(this CombinedResult<T1, ScoringConfigurationFactory, T2> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ScoringConfigurationFactory, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2>(this CombinedResult<T1, T2, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ScoringConfigurationFactory, T1, T2, T3, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3>(this CombinedResult<ScoringConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, T2, T3, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3>(this CombinedResult<T1, ScoringConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ScoringConfigurationFactory, T3, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3>(this CombinedResult<T1, T2, ScoringConfigurationFactory, T3> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ScoringConfigurationFactory, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3>(this CombinedResult<T1, T2, T3, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ScoringConfigurationFactory, T1, T2, T3, T4, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3, T4>(this CombinedResult<ScoringConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ScoringConfigurationFactory, T2, T3, T4, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3, T4>(this CombinedResult<T1, ScoringConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ScoringConfigurationFactory, T3, T4, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3, T4>(this CombinedResult<T1, T2, ScoringConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ScoringConfigurationFactory, T4, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ScoringConfigurationFactory, T4> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ScoringConfigurationFactory, InnerScoringConfigurationSignalsFactory> WithSignals<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ScoringConfigurationFactory> combinedResult, Action<Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSignals(combinedResult.T5, subFactoryAction).T2);
}
