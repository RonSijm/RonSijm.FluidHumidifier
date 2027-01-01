// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ResilienceHubV2;

public class InnerTestTemplateActionFactory(Action<Humidifier.ResilienceHubV2.TestTemplateTypes.Action> factoryAction = null) : SubResourceFactory<Humidifier.ResilienceHubV2.TestTemplateTypes.Action>
{

    protected override Humidifier.ResilienceHubV2.TestTemplateTypes.Action Create()
    {
        var actionResult = CreateAction();
        factoryAction?.Invoke(actionResult);

        return actionResult;
    }

    private Humidifier.ResilienceHubV2.TestTemplateTypes.Action CreateAction()
    {
        var actionResult = new Humidifier.ResilienceHubV2.TestTemplateTypes.Action();

        return actionResult;
    }

} // End Of Class

public static class InnerTestTemplateActionFactoryExtensions
{
}
