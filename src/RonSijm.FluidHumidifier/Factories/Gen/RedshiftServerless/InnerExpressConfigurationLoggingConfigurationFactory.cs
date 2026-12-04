// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RedshiftServerless;

public class InnerExpressConfigurationLoggingConfigurationFactory(Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration>
{

    internal InnerExpressConfigurationS3TablePublishStatusFactory S3TablePublishStatusFactory { get; set; }

    protected override Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration Create()
    {
        var loggingConfigurationResult = CreateLoggingConfiguration();
        factoryAction?.Invoke(loggingConfigurationResult);

        return loggingConfigurationResult;
    }

    private Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration CreateLoggingConfiguration()
    {
        var loggingConfigurationResult = new Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration();

        return loggingConfigurationResult;
    }
    public override void CreateChildren(Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration result)
    {
        base.CreateChildren(result);

        result.S3TablePublishStatus ??= S3TablePublishStatusFactory?.Build();
    }

} // End Of Class

public static class InnerExpressConfigurationLoggingConfigurationFactoryExtensions
{
    public static CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus(this InnerExpressConfigurationLoggingConfigurationFactory parentFactory, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null)
    {
        parentFactory.S3TablePublishStatusFactory = new InnerExpressConfigurationS3TablePublishStatusFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.S3TablePublishStatusFactory);
    }

    public static CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1>(this CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1>(this CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1, T2, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2>(this CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory, T2, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2>(this CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory, T2> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExpressConfigurationLoggingConfigurationFactory, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2>(this CombinedResult<T1, T2, InnerExpressConfigurationLoggingConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1, T2, T3, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3>(this CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory, T2, T3, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3>(this CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExpressConfigurationLoggingConfigurationFactory, T3, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3>(this CombinedResult<T1, T2, InnerExpressConfigurationLoggingConfigurationFactory, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExpressConfigurationLoggingConfigurationFactory, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerExpressConfigurationLoggingConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1, T2, T3, T4, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3, T4>(this CombinedResult<InnerExpressConfigurationLoggingConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory, T2, T3, T4, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3, T4>(this CombinedResult<T1, InnerExpressConfigurationLoggingConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExpressConfigurationLoggingConfigurationFactory, T3, T4, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerExpressConfigurationLoggingConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExpressConfigurationLoggingConfigurationFactory, T4, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerExpressConfigurationLoggingConfigurationFactory, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerExpressConfigurationLoggingConfigurationFactory, InnerExpressConfigurationS3TablePublishStatusFactory> WithS3TablePublishStatus<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerExpressConfigurationLoggingConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3TablePublishStatus(combinedResult.T5, subFactoryAction).T2);
}
