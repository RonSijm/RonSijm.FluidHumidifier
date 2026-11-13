// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertTargetFactory(Action<Humidifier.CloudWatch.AlertTypes.Target> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.Target>
{

    protected override Humidifier.CloudWatch.AlertTypes.Target Create()
    {
        var targetResult = CreateTarget();
        factoryAction?.Invoke(targetResult);

        return targetResult;
    }

    private Humidifier.CloudWatch.AlertTypes.Target CreateTarget()
    {
        var targetResult = new Humidifier.CloudWatch.AlertTypes.Target();

        return targetResult;
    }

} // End Of Class

public static class InnerAlertTargetFactoryExtensions
{
}
