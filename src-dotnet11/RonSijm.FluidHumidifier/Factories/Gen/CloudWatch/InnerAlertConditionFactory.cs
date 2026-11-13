// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertConditionFactory(Action<Humidifier.CloudWatch.AlertTypes.Condition> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.Condition>
{

    protected override Humidifier.CloudWatch.AlertTypes.Condition Create()
    {
        var conditionResult = CreateCondition();
        factoryAction?.Invoke(conditionResult);

        return conditionResult;
    }

    private Humidifier.CloudWatch.AlertTypes.Condition CreateCondition()
    {
        var conditionResult = new Humidifier.CloudWatch.AlertTypes.Condition();

        return conditionResult;
    }

} // End Of Class

public static class InnerAlertConditionFactoryExtensions
{
}
