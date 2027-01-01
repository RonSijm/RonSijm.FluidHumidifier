// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.IAM;

public class InnerWorkloadIdentityProviderOutboundSignersFactory(Action<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners> factoryAction = null) : SubResourceFactory<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners>
{

    internal InnerWorkloadIdentityProviderX509Factory X509Factory { get; set; }

    protected override Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners Create()
    {
        var outboundSignersResult = CreateOutboundSigners();
        factoryAction?.Invoke(outboundSignersResult);

        return outboundSignersResult;
    }

    private Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners CreateOutboundSigners()
    {
        var outboundSignersResult = new Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners();

        return outboundSignersResult;
    }
    public override void CreateChildren(Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners result)
    {
        base.CreateChildren(result);

        result.X509 ??= X509Factory?.Build();
    }

} // End Of Class

public static class InnerWorkloadIdentityProviderOutboundSignersFactoryExtensions
{
    public static CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, InnerWorkloadIdentityProviderX509Factory> WithX509(this InnerWorkloadIdentityProviderOutboundSignersFactory parentFactory, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null)
    {
        parentFactory.X509Factory = new InnerWorkloadIdentityProviderX509Factory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.X509Factory);
    }

    public static CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1, InnerWorkloadIdentityProviderX509Factory> WithX509<T1>(this CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, WithX509(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory, InnerWorkloadIdentityProviderX509Factory> WithX509<T1>(this CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, WithX509(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1, T2, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2>(this CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1, T2> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory, T2, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2>(this CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory, T2> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerWorkloadIdentityProviderOutboundSignersFactory, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2>(this CombinedResult<T1, T2, InnerWorkloadIdentityProviderOutboundSignersFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1, T2, T3, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3>(this CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1, T2, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory, T2, T3, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3>(this CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory, T2, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerWorkloadIdentityProviderOutboundSignersFactory, T3, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3>(this CombinedResult<T1, T2, InnerWorkloadIdentityProviderOutboundSignersFactory, T3> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerWorkloadIdentityProviderOutboundSignersFactory, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerWorkloadIdentityProviderOutboundSignersFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1, T2, T3, T4, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3, T4>(this CombinedResult<InnerWorkloadIdentityProviderOutboundSignersFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory, T2, T3, T4, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3, T4>(this CombinedResult<T1, InnerWorkloadIdentityProviderOutboundSignersFactory, T2, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerWorkloadIdentityProviderOutboundSignersFactory, T3, T4, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerWorkloadIdentityProviderOutboundSignersFactory, T3, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerWorkloadIdentityProviderOutboundSignersFactory, T4, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerWorkloadIdentityProviderOutboundSignersFactory, T4> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerWorkloadIdentityProviderOutboundSignersFactory, InnerWorkloadIdentityProviderX509Factory> WithX509<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerWorkloadIdentityProviderOutboundSignersFactory> combinedResult, Action<Humidifier.IAM.WorkloadIdentityProviderTypes.X509> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithX509(combinedResult.T5, subFactoryAction).T2);
}
