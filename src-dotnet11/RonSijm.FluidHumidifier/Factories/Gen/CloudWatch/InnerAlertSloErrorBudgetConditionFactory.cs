// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertSloErrorBudgetConditionFactory(Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition>
{

    protected override Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition Create()
    {
        var sloErrorBudgetConditionResult = CreateSloErrorBudgetCondition();
        factoryAction?.Invoke(sloErrorBudgetConditionResult);

        return sloErrorBudgetConditionResult;
    }

    private Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition CreateSloErrorBudgetCondition()
    {
        var sloErrorBudgetConditionResult = new Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition();

        return sloErrorBudgetConditionResult;
    }

} // End Of Class

public static class InnerAlertSloErrorBudgetConditionFactoryExtensions
{
}
