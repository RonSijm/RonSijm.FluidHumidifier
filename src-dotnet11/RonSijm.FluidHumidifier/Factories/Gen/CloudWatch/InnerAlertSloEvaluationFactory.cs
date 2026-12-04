// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertSloEvaluationFactory(Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.SloEvaluation>
{

    protected override Humidifier.CloudWatch.AlertTypes.SloEvaluation Create()
    {
        var sloEvaluationResult = CreateSloEvaluation();
        factoryAction?.Invoke(sloEvaluationResult);

        return sloEvaluationResult;
    }

    private Humidifier.CloudWatch.AlertTypes.SloEvaluation CreateSloEvaluation()
    {
        var sloEvaluationResult = new Humidifier.CloudWatch.AlertTypes.SloEvaluation();

        return sloEvaluationResult;
    }

} // End Of Class

public static class InnerAlertSloEvaluationFactoryExtensions
{
}
