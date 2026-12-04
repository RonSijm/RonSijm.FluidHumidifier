// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertSloBurnRateConditionFactory(Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition>
{

    protected override Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition Create()
    {
        var sloBurnRateConditionResult = CreateSloBurnRateCondition();
        factoryAction?.Invoke(sloBurnRateConditionResult);

        return sloBurnRateConditionResult;
    }

    private Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition CreateSloBurnRateCondition()
    {
        var sloBurnRateConditionResult = new Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition();

        return sloBurnRateConditionResult;
    }

} // End Of Class

public static class InnerAlertSloBurnRateConditionFactoryExtensions
{
}
