// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ImageBuilder;

public class InnerImageImageScanningConfigurationFactory(Action<Humidifier.ImageBuilder.ImageTypes.ImageScanningConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ImageBuilder.ImageTypes.ImageScanningConfiguration>
{

    internal InnerImageEcrConfigurationFactory EcrConfigurationFactory { get; set; }

    internal InnerImageScanResultConditionFactory ScanResultConditionFactory { get; set; }

    protected override Humidifier.ImageBuilder.ImageTypes.ImageScanningConfiguration Create()
    {
        var imageScanningConfigurationResult = CreateImageScanningConfiguration();
        factoryAction?.Invoke(imageScanningConfigurationResult);

        return imageScanningConfigurationResult;
    }

    private Humidifier.ImageBuilder.ImageTypes.ImageScanningConfiguration CreateImageScanningConfiguration()
    {
        var imageScanningConfigurationResult = new Humidifier.ImageBuilder.ImageTypes.ImageScanningConfiguration();

        return imageScanningConfigurationResult;
    }
    public override void CreateChildren(Humidifier.ImageBuilder.ImageTypes.ImageScanningConfiguration result)
    {
        base.CreateChildren(result);

        result.EcrConfiguration ??= EcrConfigurationFactory?.Build();
        result.ScanResultCondition ??= ScanResultConditionFactory?.Build();
    }

} // End Of Class

public static class InnerImageImageScanningConfigurationFactoryExtensions
{
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, InnerImageEcrConfigurationFactory> WithEcrConfiguration(this InnerImageImageScanningConfigurationFactory parentFactory, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null)
    {
        parentFactory.EcrConfigurationFactory = new InnerImageEcrConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EcrConfigurationFactory);
    }

    public static CombinedResult<InnerImageImageScanningConfigurationFactory, InnerImageScanResultConditionFactory> WithScanResultCondition(this InnerImageImageScanningConfigurationFactory parentFactory, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null)
    {
        parentFactory.ScanResultConditionFactory = new InnerImageScanResultConditionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ScanResultConditionFactory);
    }

    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3, T4, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3, T4, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3, T4, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory, T4, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerImageImageScanningConfigurationFactory, InnerImageEcrConfigurationFactory> WithEcrConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.EcrConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEcrConfiguration(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, InnerImageScanResultConditionFactory> WithScanResultCondition<T1>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithScanResultCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, InnerImageScanResultConditionFactory> WithScanResultCondition<T1>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithScanResultCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2>(this CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3>(this CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3, T4, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3, T4>(this CombinedResult<InnerImageImageScanningConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3, T4, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3, T4>(this CombinedResult<T1, InnerImageImageScanningConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3, T4, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerImageImageScanningConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory, T4, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerImageImageScanningConfigurationFactory, T4> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerImageImageScanningConfigurationFactory, InnerImageScanResultConditionFactory> WithScanResultCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerImageImageScanningConfigurationFactory> combinedResult, Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScanResultCondition(combinedResult.T5, subFactoryAction).T2);
}
