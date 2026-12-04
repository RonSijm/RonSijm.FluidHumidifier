// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileEntryHttpFactory(Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileEntryTypes.Http>
{

    internal InnerProfileEntryAuthenticationFactory AuthenticationFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileEntryTypes.Http Create()
    {
        var httpResult = CreateHttp();
        factoryAction?.Invoke(httpResult);

        return httpResult;
    }

    private Humidifier.CloudExtensions.ProfileEntryTypes.Http CreateHttp()
    {
        var httpResult = new Humidifier.CloudExtensions.ProfileEntryTypes.Http();

        return httpResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileEntryTypes.Http result)
    {
        base.CreateChildren(result);

        result.Authentication ??= AuthenticationFactory?.Build();
    }

} // End Of Class

public static class InnerProfileEntryHttpFactoryExtensions
{
    public static CombinedResult<InnerProfileEntryHttpFactory, InnerProfileEntryAuthenticationFactory> WithAuthentication(this InnerProfileEntryHttpFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null)
    {
        parentFactory.AuthenticationFactory = new InnerProfileEntryAuthenticationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AuthenticationFactory);
    }

    public static CombinedResult<InnerProfileEntryHttpFactory, T1, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1>(this CombinedResult<InnerProfileEntryHttpFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryHttpFactory, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1>(this CombinedResult<T1, InnerProfileEntryHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryHttpFactory, T1, T2, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2>(this CombinedResult<InnerProfileEntryHttpFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryHttpFactory, T2, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2>(this CombinedResult<T1, InnerProfileEntryHttpFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryHttpFactory, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2>(this CombinedResult<T1, T2, InnerProfileEntryHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryHttpFactory, T1, T2, T3, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<InnerProfileEntryHttpFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryHttpFactory, T2, T3, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<T1, InnerProfileEntryHttpFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryHttpFactory, T3, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileEntryHttpFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryHttpFactory, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileEntryHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryHttpFactory, T1, T2, T3, T4, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<InnerProfileEntryHttpFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryHttpFactory, T2, T3, T4, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileEntryHttpFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryHttpFactory, T3, T4, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileEntryHttpFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryHttpFactory, T4, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileEntryHttpFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileEntryHttpFactory, InnerProfileEntryAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileEntryHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T5, subFactoryAction).T2);
}
