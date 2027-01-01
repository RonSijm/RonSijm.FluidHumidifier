// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerTestCaseScenarioStopConditionsFactory(Action<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions> factoryAction = null) : SubResourceFactory<Humidifier.Connect.TestCaseTypes.ScenarioStopConditions>
{

    protected override Humidifier.Connect.TestCaseTypes.ScenarioStopConditions Create()
    {
        var scenarioStopConditionsResult = CreateScenarioStopConditions();
        factoryAction?.Invoke(scenarioStopConditionsResult);

        return scenarioStopConditionsResult;
    }

    private Humidifier.Connect.TestCaseTypes.ScenarioStopConditions CreateScenarioStopConditions()
    {
        var scenarioStopConditionsResult = new Humidifier.Connect.TestCaseTypes.ScenarioStopConditions();

        return scenarioStopConditionsResult;
    }

} // End Of Class

public static class InnerTestCaseScenarioStopConditionsFactoryExtensions
{
}
