// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RedshiftServerless;

public class ExpressConfigurationFactory(string resourceName = null, Action<Humidifier.RedshiftServerless.ExpressConfiguration> factoryAction = null) : ResourceFactory<Humidifier.RedshiftServerless.ExpressConfiguration>(resourceName)
{

    internal List<InnerExpressConfigurationConfigParameterFactory> ConfigParametersFactories { get; set; } = [];

    internal InnerExpressConfigurationLoggingConfigurationFactory LoggingConfigurationFactory { get; set; }

    protected override Humidifier.RedshiftServerless.ExpressConfiguration Create()
    {
        var expressConfigurationResult = CreateExpressConfiguration();
        factoryAction?.Invoke(expressConfigurationResult);

        return expressConfigurationResult;
    }

    private Humidifier.RedshiftServerless.ExpressConfiguration CreateExpressConfiguration()
    {
        var expressConfigurationResult = new Humidifier.RedshiftServerless.ExpressConfiguration
        {
            GivenName = InputResourceName,
        };

        return expressConfigurationResult;
    }
    public override void CreateChildren(Humidifier.RedshiftServerless.ExpressConfiguration result)
    {
        base.CreateChildren(result);

        result.ConfigParameters = ConfigParametersFactories.Any() ? ConfigParametersFactories.Select(x => x.Build()).ToList() : null;
        result.LoggingConfiguration ??= LoggingConfigurationFactory?.Build();
    }

} // End Of Class

public static class ExpressConfigurationFactoryExtensions
{
    public static CombinedResult<ExpressConfigurationFactory, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters(this ExpressConfigurationFactory parentFactory, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null)
    {
        var factory = new InnerExpressConfigurationConfigParameterFactory(subFactoryAction);
        parentFactory.ConfigParametersFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<ExpressConfigurationFactory, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration(this ExpressConfigurationFactory parentFactory, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null)
    {
        parentFactory.LoggingConfigurationFactory = new InnerExpressConfigurationLoggingConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.LoggingConfigurationFactory);
    }

    public static CombinedResult<ExpressConfigurationFactory, T1, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1>(this CombinedResult<ExpressConfigurationFactory, T1> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, WithConfigParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1>(this CombinedResult<T1, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, WithConfigParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ExpressConfigurationFactory, T1, T2, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2>(this CombinedResult<ExpressConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, T2, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2>(this CombinedResult<T1, ExpressConfigurationFactory, T2> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExpressConfigurationFactory, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2>(this CombinedResult<T1, T2, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ExpressConfigurationFactory, T1, T2, T3, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3>(this CombinedResult<ExpressConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, T2, T3, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3>(this CombinedResult<T1, ExpressConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExpressConfigurationFactory, T3, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3>(this CombinedResult<T1, T2, ExpressConfigurationFactory, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExpressConfigurationFactory, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3>(this CombinedResult<T1, T2, T3, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ExpressConfigurationFactory, T1, T2, T3, T4, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3, T4>(this CombinedResult<ExpressConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, T2, T3, T4, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3, T4>(this CombinedResult<T1, ExpressConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExpressConfigurationFactory, T3, T4, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, ExpressConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExpressConfigurationFactory, T4, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ExpressConfigurationFactory, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ExpressConfigurationFactory, InnerExpressConfigurationConfigParameterFactory> WithConfigParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConfigParameters(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ExpressConfigurationFactory, T1, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1>(this CombinedResult<ExpressConfigurationFactory, T1> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1>(this CombinedResult<T1, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ExpressConfigurationFactory, T1, T2, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2>(this CombinedResult<ExpressConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, T2, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2>(this CombinedResult<T1, ExpressConfigurationFactory, T2> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExpressConfigurationFactory, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2>(this CombinedResult<T1, T2, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ExpressConfigurationFactory, T1, T2, T3, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3>(this CombinedResult<ExpressConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, T2, T3, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3>(this CombinedResult<T1, ExpressConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExpressConfigurationFactory, T3, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, ExpressConfigurationFactory, T3> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExpressConfigurationFactory, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ExpressConfigurationFactory, T1, T2, T3, T4, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3, T4>(this CombinedResult<ExpressConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ExpressConfigurationFactory, T2, T3, T4, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, ExpressConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ExpressConfigurationFactory, T3, T4, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, ExpressConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ExpressConfigurationFactory, T4, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ExpressConfigurationFactory, T4> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ExpressConfigurationFactory, InnerExpressConfigurationLoggingConfigurationFactory> WithLoggingConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ExpressConfigurationFactory> combinedResult, Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithLoggingConfiguration(combinedResult.T5, subFactoryAction).T2);
}
