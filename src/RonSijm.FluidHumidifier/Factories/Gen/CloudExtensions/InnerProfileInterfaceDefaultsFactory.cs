// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileInterfaceDefaultsFactory(Action<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults>
{

    internal InnerProfileHttpFactory HttpFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults Create()
    {
        var interfaceDefaultsResult = CreateInterfaceDefaults();
        factoryAction?.Invoke(interfaceDefaultsResult);

        return interfaceDefaultsResult;
    }

    private Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults CreateInterfaceDefaults()
    {
        var interfaceDefaultsResult = new Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults();

        return interfaceDefaultsResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileTypes.InterfaceDefaults result)
    {
        base.CreateChildren(result);

        result.Http ??= HttpFactory?.Build();
    }

} // End Of Class

public static class InnerProfileInterfaceDefaultsFactoryExtensions
{
    public static CombinedResult<InnerProfileInterfaceDefaultsFactory, InnerProfileHttpFactory> WithHttp(this InnerProfileInterfaceDefaultsFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null)
    {
        parentFactory.HttpFactory = new InnerProfileHttpFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HttpFactory);
    }

    public static CombinedResult<InnerProfileInterfaceDefaultsFactory, T1, InnerProfileHttpFactory> WithHttp<T1>(this CombinedResult<InnerProfileInterfaceDefaultsFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileInterfaceDefaultsFactory, InnerProfileHttpFactory> WithHttp<T1>(this CombinedResult<T1, InnerProfileInterfaceDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileInterfaceDefaultsFactory, T1, T2, InnerProfileHttpFactory> WithHttp<T1, T2>(this CombinedResult<InnerProfileInterfaceDefaultsFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileInterfaceDefaultsFactory, T2, InnerProfileHttpFactory> WithHttp<T1, T2>(this CombinedResult<T1, InnerProfileInterfaceDefaultsFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileInterfaceDefaultsFactory, InnerProfileHttpFactory> WithHttp<T1, T2>(this CombinedResult<T1, T2, InnerProfileInterfaceDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileInterfaceDefaultsFactory, T1, T2, T3, InnerProfileHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<InnerProfileInterfaceDefaultsFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileInterfaceDefaultsFactory, T2, T3, InnerProfileHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<T1, InnerProfileInterfaceDefaultsFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileInterfaceDefaultsFactory, T3, InnerProfileHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileInterfaceDefaultsFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileInterfaceDefaultsFactory, InnerProfileHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileInterfaceDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileInterfaceDefaultsFactory, T1, T2, T3, T4, InnerProfileHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<InnerProfileInterfaceDefaultsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileInterfaceDefaultsFactory, T2, T3, T4, InnerProfileHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileInterfaceDefaultsFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileInterfaceDefaultsFactory, T3, T4, InnerProfileHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileInterfaceDefaultsFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileInterfaceDefaultsFactory, T4, InnerProfileHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileInterfaceDefaultsFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileInterfaceDefaultsFactory, InnerProfileHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileInterfaceDefaultsFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T5, subFactoryAction).T2);
}
