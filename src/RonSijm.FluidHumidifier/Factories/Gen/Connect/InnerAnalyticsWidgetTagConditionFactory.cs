// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsWidgetTagConditionFactory(Action<Humidifier.Connect.AnalyticsWidgetTypes.TagCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsWidgetTypes.TagCondition>
{

    protected override Humidifier.Connect.AnalyticsWidgetTypes.TagCondition Create()
    {
        var tagConditionResult = CreateTagCondition();
        factoryAction?.Invoke(tagConditionResult);

        return tagConditionResult;
    }

    private Humidifier.Connect.AnalyticsWidgetTypes.TagCondition CreateTagCondition()
    {
        var tagConditionResult = new Humidifier.Connect.AnalyticsWidgetTypes.TagCondition();

        return tagConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsWidgetTagConditionFactoryExtensions
{
}
