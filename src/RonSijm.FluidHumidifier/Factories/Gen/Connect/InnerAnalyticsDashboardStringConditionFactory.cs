// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardStringConditionFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.StringCondition Create()
    {
        var stringConditionResult = CreateStringCondition();
        factoryAction?.Invoke(stringConditionResult);

        return stringConditionResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.StringCondition CreateStringCondition()
    {
        var stringConditionResult = new Humidifier.Connect.AnalyticsDashboardTypes.StringCondition();

        return stringConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardStringConditionFactoryExtensions
{
}
