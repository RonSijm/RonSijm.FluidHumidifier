// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileEntryAuthenticationFactory(Action<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileEntryTypes.Authentication>
{

    internal InnerProfileEntryExtensionKeyFactory ExtensionKeyFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileEntryTypes.Authentication Create()
    {
        var authenticationResult = CreateAuthentication();
        factoryAction?.Invoke(authenticationResult);

        return authenticationResult;
    }

    private Humidifier.CloudExtensions.ProfileEntryTypes.Authentication CreateAuthentication()
    {
        var authenticationResult = new Humidifier.CloudExtensions.ProfileEntryTypes.Authentication();

        return authenticationResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileEntryTypes.Authentication result)
    {
        base.CreateChildren(result);

        result.ExtensionKey ??= ExtensionKeyFactory?.Build();
    }

} // End Of Class

public static class InnerProfileEntryAuthenticationFactoryExtensions
{
    public static CombinedResult<InnerProfileEntryAuthenticationFactory, InnerProfileEntryExtensionKeyFactory> WithExtensionKey(this InnerProfileEntryAuthenticationFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null)
    {
        parentFactory.ExtensionKeyFactory = new InnerProfileEntryExtensionKeyFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ExtensionKeyFactory);
    }

    public static CombinedResult<InnerProfileEntryAuthenticationFactory, T1, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1>(this CombinedResult<InnerProfileEntryAuthenticationFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryAuthenticationFactory, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1>(this CombinedResult<T1, InnerProfileEntryAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryAuthenticationFactory, T1, T2, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2>(this CombinedResult<InnerProfileEntryAuthenticationFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryAuthenticationFactory, T2, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2>(this CombinedResult<T1, InnerProfileEntryAuthenticationFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryAuthenticationFactory, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2>(this CombinedResult<T1, T2, InnerProfileEntryAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryAuthenticationFactory, T1, T2, T3, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<InnerProfileEntryAuthenticationFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryAuthenticationFactory, T2, T3, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<T1, InnerProfileEntryAuthenticationFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryAuthenticationFactory, T3, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileEntryAuthenticationFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryAuthenticationFactory, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileEntryAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryAuthenticationFactory, T1, T2, T3, T4, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<InnerProfileEntryAuthenticationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryAuthenticationFactory, T2, T3, T4, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileEntryAuthenticationFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryAuthenticationFactory, T3, T4, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileEntryAuthenticationFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryAuthenticationFactory, T4, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileEntryAuthenticationFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileEntryAuthenticationFactory, InnerProfileEntryExtensionKeyFactory> WithExtensionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileEntryAuthenticationFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionKey(combinedResult.T5, subFactoryAction).T2);
}
