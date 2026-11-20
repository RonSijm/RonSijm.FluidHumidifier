// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeHttpPostLifecycleHookActionFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction>
{

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction Create()
    {
        var httpPostLifecycleHookActionResult = CreateHttpPostLifecycleHookAction();
        factoryAction?.Invoke(httpPostLifecycleHookActionResult);

        return httpPostLifecycleHookActionResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction CreateHttpPostLifecycleHookAction()
    {
        var httpPostLifecycleHookActionResult = new Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction();

        return httpPostLifecycleHookActionResult;
    }

} // End Of Class

public static class InnerRuntimeHttpPostLifecycleHookActionFactoryExtensions
{
}
