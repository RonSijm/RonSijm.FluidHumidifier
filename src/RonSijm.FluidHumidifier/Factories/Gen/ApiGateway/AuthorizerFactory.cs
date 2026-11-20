// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ApiGateway;

public class AuthorizerFactory(string resourceName = null, Action<Humidifier.ApiGateway.Authorizer> factoryAction = null) : ResourceFactory<Humidifier.ApiGateway.Authorizer>(resourceName)
{

    internal InnerAuthorizerJwtConfigurationFactory JwtConfigurationFactory { get; set; }

    protected override Humidifier.ApiGateway.Authorizer Create()
    {
        var authorizerResult = CreateAuthorizer();
        factoryAction?.Invoke(authorizerResult);

        return authorizerResult;
    }

    private Humidifier.ApiGateway.Authorizer CreateAuthorizer()
    {
        var authorizerResult = new Humidifier.ApiGateway.Authorizer
        {
            GivenName = InputResourceName,
        };

        return authorizerResult;
    }
    public override void CreateChildren(Humidifier.ApiGateway.Authorizer result)
    {
        base.CreateChildren(result);

        result.JwtConfiguration ??= JwtConfigurationFactory?.Build();
    }

} // End Of Class

public static class AuthorizerFactoryExtensions
{
    public static CombinedResult<AuthorizerFactory, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration(this AuthorizerFactory parentFactory, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null)
    {
        parentFactory.JwtConfigurationFactory = new InnerAuthorizerJwtConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.JwtConfigurationFactory);
    }

    public static CombinedResult<AuthorizerFactory, T1, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1>(this CombinedResult<AuthorizerFactory, T1> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AuthorizerFactory, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1>(this CombinedResult<T1, AuthorizerFactory> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<AuthorizerFactory, T1, T2, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2>(this CombinedResult<AuthorizerFactory, T1, T2> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AuthorizerFactory, T2, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2>(this CombinedResult<T1, AuthorizerFactory, T2> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AuthorizerFactory, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2>(this CombinedResult<T1, T2, AuthorizerFactory> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<AuthorizerFactory, T1, T2, T3, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3>(this CombinedResult<AuthorizerFactory, T1, T2, T3> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AuthorizerFactory, T2, T3, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3>(this CombinedResult<T1, AuthorizerFactory, T2, T3> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AuthorizerFactory, T3, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, AuthorizerFactory, T3> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AuthorizerFactory, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, AuthorizerFactory> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<AuthorizerFactory, T1, T2, T3, T4, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3, T4>(this CombinedResult<AuthorizerFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AuthorizerFactory, T2, T3, T4, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, AuthorizerFactory, T2, T3, T4> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AuthorizerFactory, T3, T4, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, AuthorizerFactory, T3, T4> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AuthorizerFactory, T4, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, AuthorizerFactory, T4> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, AuthorizerFactory, InnerAuthorizerJwtConfigurationFactory> WithJwtConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, AuthorizerFactory> combinedResult, Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithJwtConfiguration(combinedResult.T5, subFactoryAction).T2);
}
