// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class TestTemplateFactory(string resourceName = null, Action<Humidifier.ResilienceHubV2.TestTemplate> factoryAction = null) : ResourceFactory<Humidifier.ResilienceHubV2.TestTemplate>(resourceName)
{

    internal List<InnerTestTemplateActionFactory> ActionsFactories { get; set; } = [];

    protected override Humidifier.ResilienceHubV2.TestTemplate Create()
    {
        var testTemplateResult = CreateTestTemplate();
        factoryAction?.Invoke(testTemplateResult);

        return testTemplateResult;
    }

    private Humidifier.ResilienceHubV2.TestTemplate CreateTestTemplate()
    {
        var testTemplateResult = new Humidifier.ResilienceHubV2.TestTemplate
        {
            GivenName = InputResourceName,
        };

        return testTemplateResult;
    }
    public override void CreateChildren(Humidifier.ResilienceHubV2.TestTemplate result)
    {
        base.CreateChildren(result);

        result.Actions = ActionsFactories.Any() ? ActionsFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class TestTemplateFactoryExtensions
{
    public static CombinedResult<TestTemplateFactory, InnerTestTemplateActionFactory> WithActions(this TestTemplateFactory parentFactory, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null)
    {
        var factory = new InnerTestTemplateActionFactory(subFactoryAction);
        parentFactory.ActionsFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<TestTemplateFactory, T1, InnerTestTemplateActionFactory> WithActions<T1>(this CombinedResult<TestTemplateFactory, T1> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, WithActions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TestTemplateFactory, InnerTestTemplateActionFactory> WithActions<T1>(this CombinedResult<T1, TestTemplateFactory> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, WithActions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<TestTemplateFactory, T1, T2, InnerTestTemplateActionFactory> WithActions<T1, T2>(this CombinedResult<TestTemplateFactory, T1, T2> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TestTemplateFactory, T2, InnerTestTemplateActionFactory> WithActions<T1, T2>(this CombinedResult<T1, TestTemplateFactory, T2> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, TestTemplateFactory, InnerTestTemplateActionFactory> WithActions<T1, T2>(this CombinedResult<T1, T2, TestTemplateFactory> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<TestTemplateFactory, T1, T2, T3, InnerTestTemplateActionFactory> WithActions<T1, T2, T3>(this CombinedResult<TestTemplateFactory, T1, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TestTemplateFactory, T2, T3, InnerTestTemplateActionFactory> WithActions<T1, T2, T3>(this CombinedResult<T1, TestTemplateFactory, T2, T3> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, TestTemplateFactory, T3, InnerTestTemplateActionFactory> WithActions<T1, T2, T3>(this CombinedResult<T1, T2, TestTemplateFactory, T3> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, TestTemplateFactory, InnerTestTemplateActionFactory> WithActions<T1, T2, T3>(this CombinedResult<T1, T2, T3, TestTemplateFactory> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<TestTemplateFactory, T1, T2, T3, T4, InnerTestTemplateActionFactory> WithActions<T1, T2, T3, T4>(this CombinedResult<TestTemplateFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TestTemplateFactory, T2, T3, T4, InnerTestTemplateActionFactory> WithActions<T1, T2, T3, T4>(this CombinedResult<T1, TestTemplateFactory, T2, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, TestTemplateFactory, T3, T4, InnerTestTemplateActionFactory> WithActions<T1, T2, T3, T4>(this CombinedResult<T1, T2, TestTemplateFactory, T3, T4> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, TestTemplateFactory, T4, InnerTestTemplateActionFactory> WithActions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, TestTemplateFactory, T4> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, TestTemplateFactory, InnerTestTemplateActionFactory> WithActions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, TestTemplateFactory> combinedResult, Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithActions(combinedResult.T5, subFactoryAction).T2);
}
