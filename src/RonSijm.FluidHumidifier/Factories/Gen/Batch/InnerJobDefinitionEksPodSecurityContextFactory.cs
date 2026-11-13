// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Batch;

public class InnerJobDefinitionEksPodSecurityContextFactory(Action<Humidifier.Batch.JobDefinitionTypes.EksPodSecurityContext> factoryAction = null) : SubResourceFactory<Humidifier.Batch.JobDefinitionTypes.EksPodSecurityContext>
{

    internal InnerJobDefinitionEksSeccompProfileFactory SeccompProfileFactory { get; set; }

    protected override Humidifier.Batch.JobDefinitionTypes.EksPodSecurityContext Create()
    {
        var eksPodSecurityContextResult = CreateEksPodSecurityContext();
        factoryAction?.Invoke(eksPodSecurityContextResult);

        return eksPodSecurityContextResult;
    }

    private Humidifier.Batch.JobDefinitionTypes.EksPodSecurityContext CreateEksPodSecurityContext()
    {
        var eksPodSecurityContextResult = new Humidifier.Batch.JobDefinitionTypes.EksPodSecurityContext();

        return eksPodSecurityContextResult;
    }
    public override void CreateChildren(Humidifier.Batch.JobDefinitionTypes.EksPodSecurityContext result)
    {
        base.CreateChildren(result);

        result.SeccompProfile ??= SeccompProfileFactory?.Build();
    }

} // End Of Class

public static class InnerJobDefinitionEksPodSecurityContextFactoryExtensions
{
    public static CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile(this InnerJobDefinitionEksPodSecurityContextFactory parentFactory, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null)
    {
        parentFactory.SeccompProfileFactory = new InnerJobDefinitionEksSeccompProfileFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SeccompProfileFactory);
    }

    public static CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1>(this CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, WithSeccompProfile(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1>(this CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, WithSeccompProfile(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1, T2, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2>(this CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1, T2> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory, T2, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2>(this CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory, T2> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerJobDefinitionEksPodSecurityContextFactory, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2>(this CombinedResult<T1, T2, InnerJobDefinitionEksPodSecurityContextFactory> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1, T2, T3, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3>(this CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1, T2, T3> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory, T2, T3, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3>(this CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory, T2, T3> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerJobDefinitionEksPodSecurityContextFactory, T3, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3>(this CombinedResult<T1, T2, InnerJobDefinitionEksPodSecurityContextFactory, T3> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerJobDefinitionEksPodSecurityContextFactory, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerJobDefinitionEksPodSecurityContextFactory> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1, T2, T3, T4, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3, T4>(this CombinedResult<InnerJobDefinitionEksPodSecurityContextFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory, T2, T3, T4, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3, T4>(this CombinedResult<T1, InnerJobDefinitionEksPodSecurityContextFactory, T2, T3, T4> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerJobDefinitionEksPodSecurityContextFactory, T3, T4, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerJobDefinitionEksPodSecurityContextFactory, T3, T4> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerJobDefinitionEksPodSecurityContextFactory, T4, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerJobDefinitionEksPodSecurityContextFactory, T4> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerJobDefinitionEksPodSecurityContextFactory, InnerJobDefinitionEksSeccompProfileFactory> WithSeccompProfile<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerJobDefinitionEksPodSecurityContextFactory> combinedResult, Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSeccompProfile(combinedResult.T5, subFactoryAction).T2);
}
