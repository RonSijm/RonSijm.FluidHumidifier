// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class ProfileEntryFactory(string resourceName = null, Action<Humidifier.CloudExtensions.ProfileEntry> factoryAction = null) : ResourceFactory<Humidifier.CloudExtensions.ProfileEntry>(resourceName)
{

    internal List<InnerProfileEntryInterfaceFactory> InterfacesFactories { get; set; } = [];

    internal InnerProfileEntryVersionPolicyFactory VersionPolicyFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileEntry Create()
    {
        var profileEntryResult = CreateProfileEntry();
        factoryAction?.Invoke(profileEntryResult);

        return profileEntryResult;
    }

    private Humidifier.CloudExtensions.ProfileEntry CreateProfileEntry()
    {
        var profileEntryResult = new Humidifier.CloudExtensions.ProfileEntry
        {
            GivenName = InputResourceName,
        };

        return profileEntryResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileEntry result)
    {
        base.CreateChildren(result);

        result.Interfaces = InterfacesFactories.Any() ? InterfacesFactories.Select(x => x.Build()).ToList() : null;
        result.VersionPolicy ??= VersionPolicyFactory?.Build();
    }

} // End Of Class

public static class ProfileEntryFactoryExtensions
{
    public static CombinedResult<ProfileEntryFactory, InnerProfileEntryInterfaceFactory> WithInterfaces(this ProfileEntryFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null)
    {
        var factory = new InnerProfileEntryInterfaceFactory(subFactoryAction);
        parentFactory.InterfacesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<ProfileEntryFactory, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy(this ProfileEntryFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null)
    {
        parentFactory.VersionPolicyFactory = new InnerProfileEntryVersionPolicyFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.VersionPolicyFactory);
    }

    public static CombinedResult<ProfileEntryFactory, T1, InnerProfileEntryInterfaceFactory> WithInterfaces<T1>(this CombinedResult<ProfileEntryFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, WithInterfaces(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, InnerProfileEntryInterfaceFactory> WithInterfaces<T1>(this CombinedResult<T1, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, WithInterfaces(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ProfileEntryFactory, T1, T2, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2>(this CombinedResult<ProfileEntryFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, T2, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2>(this CombinedResult<T1, ProfileEntryFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileEntryFactory, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2>(this CombinedResult<T1, T2, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ProfileEntryFactory, T1, T2, T3, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3>(this CombinedResult<ProfileEntryFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, T2, T3, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3>(this CombinedResult<T1, ProfileEntryFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileEntryFactory, T3, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3>(this CombinedResult<T1, T2, ProfileEntryFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProfileEntryFactory, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3>(this CombinedResult<T1, T2, T3, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ProfileEntryFactory, T1, T2, T3, T4, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3, T4>(this CombinedResult<ProfileEntryFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, T2, T3, T4, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3, T4>(this CombinedResult<T1, ProfileEntryFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileEntryFactory, T3, T4, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3, T4>(this CombinedResult<T1, T2, ProfileEntryFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProfileEntryFactory, T4, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ProfileEntryFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ProfileEntryFactory, InnerProfileEntryInterfaceFactory> WithInterfaces<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaces(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ProfileEntryFactory, T1, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1>(this CombinedResult<ProfileEntryFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, WithVersionPolicy(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1>(this CombinedResult<T1, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, WithVersionPolicy(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ProfileEntryFactory, T1, T2, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2>(this CombinedResult<ProfileEntryFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, T2, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2>(this CombinedResult<T1, ProfileEntryFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileEntryFactory, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2>(this CombinedResult<T1, T2, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ProfileEntryFactory, T1, T2, T3, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3>(this CombinedResult<ProfileEntryFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, T2, T3, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3>(this CombinedResult<T1, ProfileEntryFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileEntryFactory, T3, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3>(this CombinedResult<T1, T2, ProfileEntryFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProfileEntryFactory, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3>(this CombinedResult<T1, T2, T3, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ProfileEntryFactory, T1, T2, T3, T4, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3, T4>(this CombinedResult<ProfileEntryFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProfileEntryFactory, T2, T3, T4, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3, T4>(this CombinedResult<T1, ProfileEntryFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProfileEntryFactory, T3, T4, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3, T4>(this CombinedResult<T1, T2, ProfileEntryFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProfileEntryFactory, T4, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ProfileEntryFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ProfileEntryFactory, InnerProfileEntryVersionPolicyFactory> WithVersionPolicy<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ProfileEntryFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.VersionPolicy> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVersionPolicy(combinedResult.T5, subFactoryAction).T2);
}
