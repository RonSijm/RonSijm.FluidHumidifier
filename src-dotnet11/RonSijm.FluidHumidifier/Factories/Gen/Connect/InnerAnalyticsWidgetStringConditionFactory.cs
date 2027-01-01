// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsWidgetStringConditionFactory(Action<Humidifier.Connect.AnalyticsWidgetTypes.StringCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsWidgetTypes.StringCondition>
{

    protected override Humidifier.Connect.AnalyticsWidgetTypes.StringCondition Create()
    {
        var stringConditionResult = CreateStringCondition();
        factoryAction?.Invoke(stringConditionResult);

        return stringConditionResult;
    }

    private Humidifier.Connect.AnalyticsWidgetTypes.StringCondition CreateStringCondition()
    {
        var stringConditionResult = new Humidifier.Connect.AnalyticsWidgetTypes.StringCondition();

        return stringConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsWidgetStringConditionFactoryExtensions
{
}
