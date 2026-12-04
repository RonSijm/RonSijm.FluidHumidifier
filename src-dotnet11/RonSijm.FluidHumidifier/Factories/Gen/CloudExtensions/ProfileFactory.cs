// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class ProfileFactory(string resourceName = null, Action<Humidifier.CloudExtensions.Profile> factoryAction = null) : ResourceFactory<Humidifier.CloudExtensions.Profile>(resourceName)
{

    internal InnerProfileExtensionDefaultsFactory ExtensionDefaultsFactory { get; set; }

    protected override Humidifier.CloudExtensions.Profile Create()
    {
        var profileResult = CreateProfile();
        factoryAction?.Invoke(profileResult);

        return profileResult;
    }

    private Humidifier.CloudExtensions.Profile CreateProfile()
    {
        var profileResult = new Humidifier.CloudExtensions.Profile
        {
            GivenName = InputResourceName,
        };

        return profileResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.Profile result)
    {
        base.CreateChildren(result);

        result.ExtensionDefaults ??= ExtensionDefaultsFactory?.Build();
    }

} // End Of Class

public static class ProfileFactoryExtensions
{
    public static CombinedResult<ProfileFactory, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults(this ProfileFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null)
    {
        parentFactory.ExtensionDefaultsFactory = new InnerProfileExtensionDefaultsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ExtensionDefaultsFactory);
    }

    public static CombinedResult<ProfileFactory, T1, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1>(this CombinedResult<ProfileFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileFactory, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1>(this CombinedResult<T1, ProfileFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ProfileFactory, T1, T2, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2>(this CombinedResult<ProfileFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileFactory, T2, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2>(this CombinedResult<T1, ProfileFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileFactory, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2>(this CombinedResult<T1, T2, ProfileFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ProfileFactory, T1, T2, T3, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3>(this CombinedResult<ProfileFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileFactory, T2, T3, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3>(this CombinedResult<T1, ProfileFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileFactory, T3, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, ProfileFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProfileFactory, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, T3, ProfileFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ProfileFactory, T1, T2, T3, T4, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3, T4>(this CombinedResult<ProfileFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileFactory, T2, T3, T4, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, ProfileFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileFactory, T3, T4, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, ProfileFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProfileFactory, T4, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ProfileFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ProfileFactory, InnerProfileExtensionDefaultsFactory> WithExtensionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ProfileFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExtensionDefaults(combinedResult.T5, subFactoryAction).T2);
}
