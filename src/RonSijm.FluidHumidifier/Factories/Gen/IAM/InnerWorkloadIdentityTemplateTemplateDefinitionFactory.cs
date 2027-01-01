// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class InnerWorkloadIdentityTemplateTemplateDefinitionFactory(Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> factoryAction = null) : SubResourceFactory<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition>
{

    protected override Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition Create()
    {
        var templateDefinitionResult = CreateTemplateDefinition();
        factoryAction?.Invoke(templateDefinitionResult);

        return templateDefinitionResult;
    }

    private Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition CreateTemplateDefinition()
    {
        var templateDefinitionResult = new Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition();

        return templateDefinitionResult;
    }

} // End Of Class

public static class InnerWorkloadIdentityTemplateTemplateDefinitionFactoryExtensions
{
}
