// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileAuthenticationFactory(Action<Humidifier.CloudExtensions.ProfileTypes.Authentication> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileTypes.Authentication>
{

    internal InnerProfileExtensionKeyFactory ExtensionKeyFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileTypes.Authentication Create()
    {
        var authenticationResult = CreateAuthentication();
        factoryAction?.Invoke(authenticationResult);

        return authenticationResult;
    }

    private Humidifier.CloudExtensions.ProfileTypes.Authentication CreateAuthentication()
    {
        var authenticationResult = new Humidifier.CloudExtensions.ProfileTypes.Authentication();

        return authenticationResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileTypes.Authentication result)
    {
        base.CreateChildren(result);

        result.ExtensionKey ??= ExtensionKeyFactory?.Build();
    }

} // End Of Class

public static class InnerProfileAuthenticationFactoryExtensions
{
    public static CombinedResult<InnerProfileAuthenticationFactory, InnerProfileExtensionKeyFactory> WithExtensionKey(this InnerProfileAuthenticationFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null)
    {
        parentFactory.ExtensionKeyFactory = new InnerProfileExtensionKeyFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ExtensionKeyFactory);
    }

    public static CombinedResult<InnerProfileAuthenticationFactory, T1, InnerProfileExtensionKeyFactory> WithExtensionKey<T1>(this CombinedResult<InnerProfileAuthenticationFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileAuthenticationFactory, InnerProfileExtensionKeyFactory> WithExtensionKey<T1>(this CombinedResult<T1, InnerProfileAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileAuthenticationFactory, T1, T2, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2>(this CombinedResult<InnerProfileAuthenticationFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileAuthenticationFactory, T2, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2>(this CombinedResult<T1, InnerProfileAuthenticationFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileAuthenticationFactory, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2>(this CombinedResult<T1, T2, InnerProfileAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileAuthenticationFactory, T1, T2, T3, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<InnerProfileAuthenticationFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileAuthenticationFactory, T2, T3, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<T1, InnerProfileAuthenticationFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileAuthenticationFactory, T3, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileAuthenticationFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileAuthenticationFactory, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileAuthenticationFactory, T1, T2, T3, T4, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<InnerProfileAuthenticationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileAuthenticationFactory, T2, T3, T4, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileAuthenticationFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileAuthenticationFactory, T3, T4, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileAuthenticationFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileAuthenticationFactory, T4, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileAuthenticationFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileAuthenticationFactory, InnerProfileExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T5, subFactoryAction).T2);
}
