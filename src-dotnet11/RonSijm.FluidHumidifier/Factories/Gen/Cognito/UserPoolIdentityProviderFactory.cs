// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class UserPoolIdentityProviderFactory(string resourceName = null, Action<Humidifier.Cognito.UserPoolIdentityProvider> factoryAction = null) : ResourceFactory<Humidifier.Cognito.UserPoolIdentityProvider>(resourceName)
{

    internal InnerUserPoolIdentityProviderAcrMappingFactory AcrMappingFactory { get; set; }

    protected override Humidifier.Cognito.UserPoolIdentityProvider Create()
    {
        var userPoolIdentityProviderResult = CreateUserPoolIdentityProvider();
        factoryAction?.Invoke(userPoolIdentityProviderResult);

        return userPoolIdentityProviderResult;
    }

    private Humidifier.Cognito.UserPoolIdentityProvider CreateUserPoolIdentityProvider()
    {
        var userPoolIdentityProviderResult = new Humidifier.Cognito.UserPoolIdentityProvider
        {
            GivenName = InputResourceName,
        };

        return userPoolIdentityProviderResult;
    }
    public override void CreateChildren(Humidifier.Cognito.UserPoolIdentityProvider result)
    {
        base.CreateChildren(result);

        result.AcrMapping ??= AcrMappingFactory?.Build();
    }

} // End Of Class

public static class UserPoolIdentityProviderFactoryExtensions
{
    public static CombinedResult<UserPoolIdentityProviderFactory, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping(this UserPoolIdentityProviderFactory parentFactory, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null)
    {
        parentFactory.AcrMappingFactory = new InnerUserPoolIdentityProviderAcrMappingFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AcrMappingFactory);
    }

    public static CombinedResult<UserPoolIdentityProviderFactory, T1, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1>(this CombinedResult<UserPoolIdentityProviderFactory, T1> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, WithAcrMapping(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolIdentityProviderFactory, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1>(this CombinedResult<T1, UserPoolIdentityProviderFactory> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, WithAcrMapping(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<UserPoolIdentityProviderFactory, T1, T2, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2>(this CombinedResult<UserPoolIdentityProviderFactory, T1, T2> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolIdentityProviderFactory, T2, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2>(this CombinedResult<T1, UserPoolIdentityProviderFactory, T2> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolIdentityProviderFactory, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2>(this CombinedResult<T1, T2, UserPoolIdentityProviderFactory> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<UserPoolIdentityProviderFactory, T1, T2, T3, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3>(this CombinedResult<UserPoolIdentityProviderFactory, T1, T2, T3> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolIdentityProviderFactory, T2, T3, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3>(this CombinedResult<T1, UserPoolIdentityProviderFactory, T2, T3> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolIdentityProviderFactory, T3, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3>(this CombinedResult<T1, T2, UserPoolIdentityProviderFactory, T3> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, UserPoolIdentityProviderFactory, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3>(this CombinedResult<T1, T2, T3, UserPoolIdentityProviderFactory> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<UserPoolIdentityProviderFactory, T1, T2, T3, T4, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3, T4>(this CombinedResult<UserPoolIdentityProviderFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolIdentityProviderFactory, T2, T3, T4, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3, T4>(this CombinedResult<T1, UserPoolIdentityProviderFactory, T2, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolIdentityProviderFactory, T3, T4, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3, T4>(this CombinedResult<T1, T2, UserPoolIdentityProviderFactory, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, UserPoolIdentityProviderFactory, T4, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, UserPoolIdentityProviderFactory, T4> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, UserPoolIdentityProviderFactory, InnerUserPoolIdentityProviderAcrMappingFactory> WithAcrMapping<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, UserPoolIdentityProviderFactory> combinedResult, Action<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAcrMapping(combinedResult.T5, subFactoryAction).T2);
}
