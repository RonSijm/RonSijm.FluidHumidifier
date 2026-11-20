// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ECS;

public class InnerTaskDefinitionTrustedExecutionConfigurationFactory(Action<Humidifier.ECS.TaskDefinitionTypes.TrustedExecutionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ECS.TaskDefinitionTypes.TrustedExecutionConfiguration>
{

    protected override Humidifier.ECS.TaskDefinitionTypes.TrustedExecutionConfiguration Create()
    {
        var trustedExecutionConfigurationResult = CreateTrustedExecutionConfiguration();
        factoryAction?.Invoke(trustedExecutionConfigurationResult);

        return trustedExecutionConfigurationResult;
    }

    private Humidifier.ECS.TaskDefinitionTypes.TrustedExecutionConfiguration CreateTrustedExecutionConfiguration()
    {
        var trustedExecutionConfigurationResult = new Humidifier.ECS.TaskDefinitionTypes.TrustedExecutionConfiguration();

        return trustedExecutionConfigurationResult;
    }

} // End Of Class

public static class InnerTaskDefinitionTrustedExecutionConfigurationFactoryExtensions
{
}
