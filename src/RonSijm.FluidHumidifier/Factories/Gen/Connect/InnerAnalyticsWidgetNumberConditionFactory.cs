// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsWidgetNumberConditionFactory(Action<Humidifier.Connect.AnalyticsWidgetTypes.NumberCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsWidgetTypes.NumberCondition>
{

    protected override Humidifier.Connect.AnalyticsWidgetTypes.NumberCondition Create()
    {
        var numberConditionResult = CreateNumberCondition();
        factoryAction?.Invoke(numberConditionResult);

        return numberConditionResult;
    }

    private Humidifier.Connect.AnalyticsWidgetTypes.NumberCondition CreateNumberCondition()
    {
        var numberConditionResult = new Humidifier.Connect.AnalyticsWidgetTypes.NumberCondition();

        return numberConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsWidgetNumberConditionFactoryExtensions
{
}
