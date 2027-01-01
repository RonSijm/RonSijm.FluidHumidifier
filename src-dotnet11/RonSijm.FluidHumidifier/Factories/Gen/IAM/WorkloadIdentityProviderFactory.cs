// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class WorkloadIdentityProviderFactory(string resourceName = null, Action<Humidifier.IAM.WorkloadIdentityProvider> factoryAction = null) : ResourceFactory<Humidifier.IAM.WorkloadIdentityProvider>(resourceName)
{

    internal InnerWorkloadIdentityProviderOutboundSignersFactory OutboundSignersFactory { get; set; }

    protected override Humidifier.IAM.WorkloadIdentityProvider Create()
    {
        var workloadIdentityProviderResult = CreateWorkloadIdentityProvider();
        factoryAction?.Invoke(workloadIdentityProviderResult);

        return workloadIdentityProviderResult;
    }

    private Humidifier.IAM.WorkloadIdentityProvider CreateWorkloadIdentityProvider()
    {
        var workloadIdentityProviderResult = new Humidifier.IAM.WorkloadIdentityProvider
        {
            GivenName = InputResourceName,
        };

        return workloadIdentityProviderResult;
    }
    public override void CreateChildren(Humidifier.IAM.WorkloadIdentityProvider result)
    {
        base.CreateChildren(result);

        result.OutboundSigners ??= OutboundSignersFactory?.Build();
    }

} // End Of Class

public static class WorkloadIdentityProviderFactoryExtensions
{
    public static CombinedResult<WorkloadIdentityProviderFactory, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners(this WorkloadIdentityProviderFactory parentFactory, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null)
    {
        parentFactory.OutboundSignersFactory = new InnerWorkloadIdentityProviderOutboundSignersFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.OutboundSignersFactory);
    }

    public static CombinedResult<WorkloadIdentityProviderFactory, T1, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1>(this CombinedResult<WorkloadIdentityProviderFactory, T1> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, WithOutboundSigners(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityProviderFactory, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1>(this CombinedResult<T1, WorkloadIdentityProviderFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, WithOutboundSigners(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<WorkloadIdentityProviderFactory, T1, T2, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2>(this CombinedResult<WorkloadIdentityProviderFactory, T1, T2> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityProviderFactory, T2, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2>(this CombinedResult<T1, WorkloadIdentityProviderFactory, T2> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, WorkloadIdentityProviderFactory, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2>(this CombinedResult<T1, T2, WorkloadIdentityProviderFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<WorkloadIdentityProviderFactory, T1, T2, T3, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3>(this CombinedResult<WorkloadIdentityProviderFactory, T1, T2, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityProviderFactory, T2, T3, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3>(this CombinedResult<T1, WorkloadIdentityProviderFactory, T2, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, WorkloadIdentityProviderFactory, T3, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3>(this CombinedResult<T1, T2, WorkloadIdentityProviderFactory, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, WorkloadIdentityProviderFactory, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3>(this CombinedResult<T1, T2, T3, WorkloadIdentityProviderFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<WorkloadIdentityProviderFactory, T1, T2, T3, T4, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3, T4>(this CombinedResult<WorkloadIdentityProviderFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, WorkloadIdentityProviderFactory, T2, T3, T4, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3, T4>(this CombinedResult<T1, WorkloadIdentityProviderFactory, T2, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, WorkloadIdentityProviderFactory, T3, T4, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3, T4>(this CombinedResult<T1, T2, WorkloadIdentityProviderFactory, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, WorkloadIdentityProviderFactory, T4, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, WorkloadIdentityProviderFactory, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, WorkloadIdentityProviderFactory, InnerWorkloadIdentityProviderOutboundSignersFactory> WithOutboundSigners<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, WorkloadIdentityProviderFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundSigners(combinedResult.T5, subFactoryAction).T2);
}
