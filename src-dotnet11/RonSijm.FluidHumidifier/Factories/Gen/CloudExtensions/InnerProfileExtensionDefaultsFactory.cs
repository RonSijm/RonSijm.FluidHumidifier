// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileExtensionDefaultsFactory(Action<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults>
{

    internal InnerProfileInterfaceDefaultsFactory InterfaceDefaultsFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults Create()
    {
        var extensionDefaultsResult = CreateExtensionDefaults();
        factoryAction?.Invoke(extensionDefaultsResult);

        return extensionDefaultsResult;
    }

    private Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults CreateExtensionDefaults()
    {
        var extensionDefaultsResult = new Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults();

        return extensionDefaultsResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileTypes.ExtensionDefaults result)
    {
        base.CreateChildren(result);

        result.InterfaceDefaults ??= InterfaceDefaultsFactory?.Build();
    }

} // End Of Class

public static class InnerProfileExtensionDefaultsFactoryExtensions
{
    public static CombinedResult<InnerProfileExtensionDefaultsFactory, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults(this InnerProfileExtensionDefaultsFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null)
    {
        parentFactory.InterfaceDefaultsFactory = new InnerProfileInterfaceDefaultsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.InterfaceDefaultsFactory);
    }

    public static CombinedResult<InnerProfileExtensionDefaultsFactory, T1, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1>(this CombinedResult<InnerProfileExtensionDefaultsFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionDefaultsFactory, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1>(this CombinedResult<T1, InnerProfileExtensionDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileExtensionDefaultsFactory, T1, T2, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2>(this CombinedResult<InnerProfileExtensionDefaultsFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionDefaultsFactory, T2, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2>(this CombinedResult<T1, InnerProfileExtensionDefaultsFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileExtensionDefaultsFactory, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2>(this CombinedResult<T1, T2, InnerProfileExtensionDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileExtensionDefaultsFactory, T1, T2, T3, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3>(this CombinedResult<InnerProfileExtensionDefaultsFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionDefaultsFactory, T2, T3, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3>(this CombinedResult<T1, InnerProfileExtensionDefaultsFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileExtensionDefaultsFactory, T3, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileExtensionDefaultsFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileExtensionDefaultsFactory, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileExtensionDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileExtensionDefaultsFactory, T1, T2, T3, T4, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3, T4>(this CombinedResult<InnerProfileExtensionDefaultsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileExtensionDefaultsFactory, T2, T3, T4, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileExtensionDefaultsFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileExtensionDefaultsFactory, T3, T4, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileExtensionDefaultsFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileExtensionDefaultsFactory, T4, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileExtensionDefaultsFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileExtensionDefaultsFactory, InnerProfileInterfaceDefaultsFactory> WithInterfaceDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileExtensionDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInterfaceDefaults(combinedResult.T5, subFactoryAction).T2);
}
