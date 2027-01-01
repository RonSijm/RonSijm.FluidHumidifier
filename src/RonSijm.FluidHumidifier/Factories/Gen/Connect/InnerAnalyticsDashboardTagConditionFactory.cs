// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardTagConditionFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.TagCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.TagCondition>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.TagCondition Create()
    {
        var tagConditionResult = CreateTagCondition();
        factoryAction?.Invoke(tagConditionResult);

        return tagConditionResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.TagCondition CreateTagCondition()
    {
        var tagConditionResult = new Humidifier.Connect.AnalyticsDashboardTypes.TagCondition();

        return tagConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardTagConditionFactoryExtensions
{
}
