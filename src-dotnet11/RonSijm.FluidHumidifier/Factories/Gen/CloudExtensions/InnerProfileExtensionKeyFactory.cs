// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileExtensionKeyFactory(Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileTypes.ExtensionKey>
{

    internal InnerProfileSecretKeyFactory SecretKeyFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileTypes.ExtensionKey Create()
    {
        var extensionKeyResult = CreateExtensionKey();
        factoryAction?.Invoke(extensionKeyResult);

        return extensionKeyResult;
    }

    private Humidifier.CloudExtensions.ProfileTypes.ExtensionKey CreateExtensionKey()
    {
        var extensionKeyResult = new Humidifier.CloudExtensions.ProfileTypes.ExtensionKey();

        return extensionKeyResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileTypes.ExtensionKey result)
    {
        base.CreateChildren(result);

        result.SecretKey ??= SecretKeyFactory?.Build();
    }

} // End Of Class

public static class InnerProfileExtensionKeyFactoryExtensions
{
    public static CombinedResult<InnerProfileExtensionKeyFactory, InnerProfileSecretKeyFactory> WithSecretKey(this InnerProfileExtensionKeyFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null)
    {
        parentFactory.SecretKeyFactory = new InnerProfileSecretKeyFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SecretKeyFactory);
    }

    public static CombinedResult<InnerProfileExtensionKeyFactory, T1, InnerProfileSecretKeyFactory> WithSecretKey<T1>(this CombinedResult<InnerProfileExtensionKeyFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionKeyFactory, InnerProfileSecretKeyFactory> WithSecretKey<T1>(this CombinedResult<T1, InnerProfileExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileExtensionKeyFactory, T1, T2, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2>(this CombinedResult<InnerProfileExtensionKeyFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionKeyFactory, T2, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2>(this CombinedResult<T1, InnerProfileExtensionKeyFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileExtensionKeyFactory, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2>(this CombinedResult<T1, T2, InnerProfileExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileExtensionKeyFactory, T1, T2, T3, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<InnerProfileExtensionKeyFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionKeyFactory, T2, T3, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<T1, InnerProfileExtensionKeyFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileExtensionKeyFactory, T3, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileExtensionKeyFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileExtensionKeyFactory, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileExtensionKeyFactory, T1, T2, T3, T4, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<InnerProfileExtensionKeyFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionKeyFactory, T2, T3, T4, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileExtensionKeyFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileExtensionKeyFactory, T3, T4, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileExtensionKeyFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileExtensionKeyFactory, T4, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileExtensionKeyFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileExtensionKeyFactory, InnerProfileSecretKeyFactory> WithSecretKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileExtensionKeyFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.SecretKey> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSecretKey(combinedResult.T5, subFactoryAction).T2);
}
