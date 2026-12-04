// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileEntryExtensionKeyFactory(Action<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey>
{

    internal InnerProfileEntrySecretKeyFactory SecretKeyFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey Create()
    {
        var extensionKeyResult = CreateExtensionKey();
        factoryAction?.Invoke(extensionKeyResult);

        return extensionKeyResult;
    }

    private Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey CreateExtensionKey()
    {
        var extensionKeyResult = new Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey();

        return extensionKeyResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileEntryTypes.ExtensionKey result)
    {
        base.CreateChildren(result);

        result.SecretKey ??= SecretKeyFactory?.Build();
    }

} // End Of Class

public static class InnerProfileEntryExtensionKeyFactoryExtensions
{
    public static CombinedResult<InnerProfileEntryExtensionKeyFactory, InnerProfileEntrySecretKeyFactory> WithSecretKey(this InnerProfileEntryExtensionKeyFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null)
    {
        parentFactory.SecretKeyFactory = new InnerProfileEntrySecretKeyFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SecretKeyFactory);
    }

    public static CombinedResult<InnerProfileEntryExtensionKeyFactory, T1, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1>(this CombinedResult<InnerProfileEntryExtensionKeyFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryExtensionKeyFactory, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1>(this CombinedResult<T1, InnerProfileEntryExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryExtensionKeyFactory, T1, T2, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2>(this CombinedResult<InnerProfileEntryExtensionKeyFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryExtensionKeyFactory, T2, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2>(this CombinedResult<T1, InnerProfileEntryExtensionKeyFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryExtensionKeyFactory, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2>(this CombinedResult<T1, T2, InnerProfileEntryExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryExtensionKeyFactory, T1, T2, T3, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<InnerProfileEntryExtensionKeyFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryExtensionKeyFactory, T2, T3, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<T1, InnerProfileEntryExtensionKeyFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryExtensionKeyFactory, T3, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileEntryExtensionKeyFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryExtensionKeyFactory, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileEntryExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryExtensionKeyFactory, T1, T2, T3, T4, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<InnerProfileEntryExtensionKeyFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryExtensionKeyFactory, T2, T3, T4, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileEntryExtensionKeyFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryExtensionKeyFactory, T3, T4, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileEntryExtensionKeyFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryExtensionKeyFactory, T4, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileEntryExtensionKeyFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileEntryExtensionKeyFactory, InnerProfileEntrySecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileEntryExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T5, subFactoryAction).T2);
}
