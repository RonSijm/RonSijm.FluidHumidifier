// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileHttpFactory(Action<Humidifier.CloudExtensions.ProfileTypes.Http> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileTypes.Http>
{

    internal InnerProfileAuthenticationFactory AuthenticationFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileTypes.Http Create()
    {
        var httpResult = CreateHttp();
        factoryAction?.Invoke(httpResult);

        return httpResult;
    }

    private Humidifier.CloudExtensions.ProfileTypes.Http CreateHttp()
    {
        var httpResult = new Humidifier.CloudExtensions.ProfileTypes.Http();

        return httpResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileTypes.Http result)
    {
        base.CreateChildren(result);

        result.Authentication ??= AuthenticationFactory?.Build();
    }

} // End Of Class

public static class InnerProfileHttpFactoryExtensions
{
    public static CombinedResult<InnerProfileHttpFactory, InnerProfileAuthenticationFactory> WithAuthentication(this InnerProfileHttpFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null)
    {
        parentFactory.AuthenticationFactory = new InnerProfileAuthenticationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AuthenticationFactory);
    }

    public static CombinedResult<InnerProfileHttpFactory, T1, InnerProfileAuthenticationFactory> WithAuthentication<T1>(this CombinedResult<InnerProfileHttpFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileHttpFactory, InnerProfileAuthenticationFactory> WithAuthentication<T1>(this CombinedResult<T1, InnerProfileHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileHttpFactory, T1, T2, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2>(this CombinedResult<InnerProfileHttpFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileHttpFactory, T2, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2>(this CombinedResult<T1, InnerProfileHttpFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileHttpFactory, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2>(this CombinedResult<T1, T2, InnerProfileHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileHttpFactory, T1, T2, T3, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<InnerProfileHttpFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileHttpFactory, T2, T3, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<T1, InnerProfileHttpFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileHttpFactory, T3, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileHttpFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileHttpFactory, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileHttpFactory, T1, T2, T3, T4, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<InnerProfileHttpFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileHttpFactory, T2, T3, T4, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileHttpFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileHttpFactory, T3, T4, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileHttpFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileHttpFactory, T4, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileHttpFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileHttpFactory, InnerProfileAuthenticationFactory> WithAuthentication<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileHttpFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAuthentication(combinedResult.T5, subFactoryAction).T2);
}
