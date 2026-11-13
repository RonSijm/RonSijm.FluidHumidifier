// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertEvaluationFactory(Action<Humidifier.CloudWatch.AlertTypes.Evaluation> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.Evaluation>
{

    protected override Humidifier.CloudWatch.AlertTypes.Evaluation Create()
    {
        var evaluationResult = CreateEvaluation();
        factoryAction?.Invoke(evaluationResult);

        return evaluationResult;
    }

    private Humidifier.CloudWatch.AlertTypes.Evaluation CreateEvaluation()
    {
        var evaluationResult = new Humidifier.CloudWatch.AlertTypes.Evaluation();

        return evaluationResult;
    }

} // End Of Class

public static class InnerAlertEvaluationFactoryExtensions
{
}
