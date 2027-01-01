// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardNumberConditionFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.NumberCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.NumberCondition>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.NumberCondition Create()
    {
        var numberConditionResult = CreateNumberCondition();
        factoryAction?.Invoke(numberConditionResult);

        return numberConditionResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.NumberCondition CreateNumberCondition()
    {
        var numberConditionResult = new Humidifier.Connect.AnalyticsDashboardTypes.NumberCondition();

        return numberConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardNumberConditionFactoryExtensions
{
}
