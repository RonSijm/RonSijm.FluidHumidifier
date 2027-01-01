// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsWidgetBooleanConditionFactory(Action<Humidifier.Connect.AnalyticsWidgetTypes.BooleanCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsWidgetTypes.BooleanCondition>
{

    protected override Humidifier.Connect.AnalyticsWidgetTypes.BooleanCondition Create()
    {
        var booleanConditionResult = CreateBooleanCondition();
        factoryAction?.Invoke(booleanConditionResult);

        return booleanConditionResult;
    }

    private Humidifier.Connect.AnalyticsWidgetTypes.BooleanCondition CreateBooleanCondition()
    {
        var booleanConditionResult = new Humidifier.Connect.AnalyticsWidgetTypes.BooleanCondition();

        return booleanConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsWidgetBooleanConditionFactoryExtensions
{
}
