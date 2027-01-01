// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class WorkloadIdentityTemplateFactory(string resourceName = null, Action<Humidifier.IAM.WorkloadIdentityTemplate> factoryAction = null) : ResourceFactory<Humidifier.IAM.WorkloadIdentityTemplate>(resourceName)
{

    internal InnerWorkloadIdentityTemplateTemplateDefinitionFactory TemplateDefinitionFactory { get; set; }

    protected override Humidifier.IAM.WorkloadIdentityTemplate Create()
    {
        var workloadIdentityTemplateResult = CreateWorkloadIdentityTemplate();
        factoryAction?.Invoke(workloadIdentityTemplateResult);

        return workloadIdentityTemplateResult;
    }

    private Humidifier.IAM.WorkloadIdentityTemplate CreateWorkloadIdentityTemplate()
    {
        var workloadIdentityTemplateResult = new Humidifier.IAM.WorkloadIdentityTemplate
        {
            GivenName = InputResourceName,
        };

        return workloadIdentityTemplateResult;
    }
    public override void CreateChildren(Humidifier.IAM.WorkloadIdentityTemplate result)
    {
        base.CreateChildren(result);

        result.TemplateDefinition ??= TemplateDefinitionFactory?.Build();
    }

} // End Of Class

public static class WorkloadIdentityTemplateFactoryExtensions
{
    public static CombinedResult<WorkloadIdentityTemplateFactory, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition(this WorkloadIdentityTemplateFactory parentFactory, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null)
    {
        parentFactory.TemplateDefinitionFactory = new InnerWorkloadIdentityTemplateTemplateDefinitionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TemplateDefinitionFactory);
    }

    public static CombinedResult<WorkloadIdentityTemplateFactory, T1, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1>(this CombinedResult<WorkloadIdentityTemplateFactory, T1> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityTemplateFactory, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1>(this CombinedResult<T1, WorkloadIdentityTemplateFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<WorkloadIdentityTemplateFactory, T1, T2, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2>(this CombinedResult<WorkloadIdentityTemplateFactory, T1, T2> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityTemplateFactory, T2, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2>(this CombinedResult<T1, WorkloadIdentityTemplateFactory, T2> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, WorkloadIdentityTemplateFactory, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2>(this CombinedResult<T1, T2, WorkloadIdentityTemplateFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<WorkloadIdentityTemplateFactory, T1, T2, T3, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3>(this CombinedResult<WorkloadIdentityTemplateFactory, T1, T2, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityTemplateFactory, T2, T3, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3>(this CombinedResult<T1, WorkloadIdentityTemplateFactory, T2, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, WorkloadIdentityTemplateFactory, T3, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3>(this CombinedResult<T1, T2, WorkloadIdentityTemplateFactory, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, WorkloadIdentityTemplateFactory, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3>(this CombinedResult<T1, T2, T3, WorkloadIdentityTemplateFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<WorkloadIdentityTemplateFactory, T1, T2, T3, T4, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3, T4>(this CombinedResult<WorkloadIdentityTemplateFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityTemplateFactory, T2, T3, T4, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3, T4>(this CombinedResult<T1, WorkloadIdentityTemplateFactory, T2, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, WorkloadIdentityTemplateFactory, T3, T4, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, WorkloadIdentityTemplateFactory, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, WorkloadIdentityTemplateFactory, T4, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, WorkloadIdentityTemplateFactory, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, WorkloadIdentityTemplateFactory, InnerWorkloadIdentityTemplateTemplateDefinitionFactory> WithTemplateDefinition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, WorkloadIdentityTemplateFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityTemplateTypes.TemplateDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateDefinition(combinedResult.T5, subFactoryAction).T2);
}
