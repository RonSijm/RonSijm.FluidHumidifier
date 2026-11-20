// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerRulePreEvaluationFiltersFactory(Action<Humidifier.Connect.RuleTypes.PreEvaluationFilters> factoryAction = null) : SubResourceFactory<Humidifier.Connect.RuleTypes.PreEvaluationFilters>
{

    protected override Humidifier.Connect.RuleTypes.PreEvaluationFilters Create()
    {
        var preEvaluationFiltersResult = CreatePreEvaluationFilters();
        factoryAction?.Invoke(preEvaluationFiltersResult);

        return preEvaluationFiltersResult;
    }

    private Humidifier.Connect.RuleTypes.PreEvaluationFilters CreatePreEvaluationFilters()
    {
        var preEvaluationFiltersResult = new Humidifier.Connect.RuleTypes.PreEvaluationFilters();

        return preEvaluationFiltersResult;
    }

} // End Of Class

public static class InnerRulePreEvaluationFiltersFactoryExtensions
{
}
