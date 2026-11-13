// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertTriggerFactory(Action<Humidifier.CloudWatch.AlertTypes.Trigger> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.Trigger>
{

    protected override Humidifier.CloudWatch.AlertTypes.Trigger Create()
    {
        var triggerResult = CreateTrigger();
        factoryAction?.Invoke(triggerResult);

        return triggerResult;
    }

    private Humidifier.CloudWatch.AlertTypes.Trigger CreateTrigger()
    {
        var triggerResult = new Humidifier.CloudWatch.AlertTypes.Trigger();

        return triggerResult;
    }

} // End Of Class

public static class InnerAlertTriggerFactoryExtensions
{
}
