// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardBooleanConditionFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.BooleanCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.BooleanCondition>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.BooleanCondition Create()
    {
        var booleanConditionResult = CreateBooleanCondition();
        factoryAction?.Invoke(booleanConditionResult);

        return booleanConditionResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.BooleanCondition CreateBooleanCondition()
    {
        var booleanConditionResult = new Humidifier.Connect.AnalyticsDashboardTypes.BooleanCondition();

        return booleanConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardBooleanConditionFactoryExtensions
{
}
