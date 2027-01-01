// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DLM;

public class InnerLifecyclePolicyCrossRegionCopyConfigurationFactory(Action<Humidifier.DLM.LifecyclePolicyTypes.CrossRegionCopyConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.DLM.LifecyclePolicyTypes.CrossRegionCopyConfiguration>
{

    internal InnerLifecyclePolicyCopyIntervalFactory CopyIntervalFactory { get; set; }

    protected override Humidifier.DLM.LifecyclePolicyTypes.CrossRegionCopyConfiguration Create()
    {
        var crossRegionCopyConfigurationResult = CreateCrossRegionCopyConfiguration();
        factoryAction?.Invoke(crossRegionCopyConfigurationResult);

        return crossRegionCopyConfigurationResult;
    }

    private Humidifier.DLM.LifecyclePolicyTypes.CrossRegionCopyConfiguration CreateCrossRegionCopyConfiguration()
    {
        var crossRegionCopyConfigurationResult = new Humidifier.DLM.LifecyclePolicyTypes.CrossRegionCopyConfiguration();

        return crossRegionCopyConfigurationResult;
    }
    public override void CreateChildren(Humidifier.DLM.LifecyclePolicyTypes.CrossRegionCopyConfiguration result)
    {
        base.CreateChildren(result);

        result.CopyInterval ??= CopyIntervalFactory?.Build();
    }

} // End Of Class

public static class InnerLifecyclePolicyCrossRegionCopyConfigurationFactoryExtensions
{
    public static CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval(this InnerLifecyclePolicyCrossRegionCopyConfigurationFactory parentFactory, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null)
    {
        parentFactory.CopyIntervalFactory = new InnerLifecyclePolicyCopyIntervalFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CopyIntervalFactory);
    }

    public static CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1>(this CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, WithCopyInterval(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1>(this CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, WithCopyInterval(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1, T2, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2>(this CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T2, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2>(this CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T2> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2>(this CombinedResult<T1, T2, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1, T2, T3, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3>(this CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T2, T3, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3>(this CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T3, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3>(this CombinedResult<T1, T2, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T3> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1, T2, T3, T4, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3, T4>(this CombinedResult<InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T2, T3, T4, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3, T4>(this CombinedResult<T1, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T3, T4, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T4, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, T4> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory, InnerLifecyclePolicyCopyIntervalFactory> WithCopyInterval<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerLifecyclePolicyCrossRegionCopyConfigurationFactory> combinedResult, Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCopyInterval(combinedResult.T5, subFactoryAction).T2);
}
