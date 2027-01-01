// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerTestCaseSyntheticCustomerScenarioFactory(Action<Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario> factoryAction = null) : SubResourceFactory<Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario>
{

    internal InnerTestCaseScenarioStopConditionsFactory StopConditionsFactory { get; set; }

    protected override Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario Create()
    {
        var syntheticCustomerScenarioResult = CreateSyntheticCustomerScenario();
        factoryAction?.Invoke(syntheticCustomerScenarioResult);

        return syntheticCustomerScenarioResult;
    }

    private Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario CreateSyntheticCustomerScenario()
    {
        var syntheticCustomerScenarioResult = new Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario();

        return syntheticCustomerScenarioResult;
    }
    public override void CreateChildren(Humidifier.Connect.TestCaseTypes.SyntheticCustomerScenario result)
    {
        base.CreateChildren(result);

        result.StopConditions ??= StopConditionsFactory?.Build();
    }

} // End Of Class

public static class InnerTestCaseSyntheticCustomerScenarioFactoryExtensions
{
    public static CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions(this InnerTestCaseSyntheticCustomerScenarioFactory parentFactory, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null)
    {
        parentFactory.StopConditionsFactory = new InnerTestCaseScenarioStopConditionsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.StopConditionsFactory);
    }

    public static CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1>(this CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, WithStopConditions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1>(this CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, WithStopConditions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1, T2, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2>(this CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1, T2> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory, T2, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2>(this CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory, T2> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTestCaseSyntheticCustomerScenarioFactory, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2>(this CombinedResult<T1, T2, InnerTestCaseSyntheticCustomerScenarioFactory> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1, T2, T3, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3>(this CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory, T2, T3, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3>(this CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory, T2, T3> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTestCaseSyntheticCustomerScenarioFactory, T3, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3>(this CombinedResult<T1, T2, InnerTestCaseSyntheticCustomerScenarioFactory, T3> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTestCaseSyntheticCustomerScenarioFactory, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerTestCaseSyntheticCustomerScenarioFactory> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1, T2, T3, T4, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3, T4>(this CombinedResult<InnerTestCaseSyntheticCustomerScenarioFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory, T2, T3, T4, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3, T4>(this CombinedResult<T1, InnerTestCaseSyntheticCustomerScenarioFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTestCaseSyntheticCustomerScenarioFactory, T3, T4, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerTestCaseSyntheticCustomerScenarioFactory, T3, T4> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTestCaseSyntheticCustomerScenarioFactory, T4, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerTestCaseSyntheticCustomerScenarioFactory, T4> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerTestCaseSyntheticCustomerScenarioFactory, InnerTestCaseScenarioStopConditionsFactory> WithStopConditions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerTestCaseSyntheticCustomerScenarioFactory> combinedResult, Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStopConditions(combinedResult.T5, subFactoryAction).T2);
}
