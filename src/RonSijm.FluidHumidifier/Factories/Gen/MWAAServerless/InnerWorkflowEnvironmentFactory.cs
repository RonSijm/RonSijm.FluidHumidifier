// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MWAAServerless;

public class InnerWorkflowEnvironmentFactory(Action<Humidifier.MWAAServerless.WorkflowTypes.Environment> factoryAction = null) : SubResourceFactory<Humidifier.MWAAServerless.WorkflowTypes.Environment>
{

    protected override Humidifier.MWAAServerless.WorkflowTypes.Environment Create()
    {
        var environmentResult = CreateEnvironment();
        factoryAction?.Invoke(environmentResult);

        return environmentResult;
    }

    private Humidifier.MWAAServerless.WorkflowTypes.Environment CreateEnvironment()
    {
        var environmentResult = new Humidifier.MWAAServerless.WorkflowTypes.Environment();

        return environmentResult;
    }

} // End Of Class

public static class InnerWorkflowEnvironmentFactoryExtensions
{
}
