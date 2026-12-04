// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudExtensions;

public class InnerProfileEntryInterfaceFactory(Action<Humidifier.CloudExtensions.ProfileEntryTypes.Interface> factoryAction = null) : SubResourceFactory<Humidifier.CloudExtensions.ProfileEntryTypes.Interface>
{

    internal InnerProfileEntryHttpFactory HttpFactory { get; set; }

    protected override Humidifier.CloudExtensions.ProfileEntryTypes.Interface Create()
    {
        var interfaceResult = CreateInterface();
        factoryAction?.Invoke(interfaceResult);

        return interfaceResult;
    }

    private Humidifier.CloudExtensions.ProfileEntryTypes.Interface CreateInterface()
    {
        var interfaceResult = new Humidifier.CloudExtensions.ProfileEntryTypes.Interface();

        return interfaceResult;
    }
    public override void CreateChildren(Humidifier.CloudExtensions.ProfileEntryTypes.Interface result)
    {
        base.CreateChildren(result);

        result.Http ??= HttpFactory?.Build();
    }

} // End Of Class

public static class InnerProfileEntryInterfaceFactoryExtensions
{
    public static CombinedResult<InnerProfileEntryInterfaceFactory, InnerProfileEntryHttpFactory> WithHttp(this InnerProfileEntryInterfaceFactory parentFactory, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null)
    {
        parentFactory.HttpFactory = new InnerProfileEntryHttpFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HttpFactory);
    }

    public static CombinedResult<InnerProfileEntryInterfaceFactory, T1, InnerProfileEntryHttpFactory> WithHttp<T1>(this CombinedResult<InnerProfileEntryInterfaceFactory, T1> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryInterfaceFactory, InnerProfileEntryHttpFactory> WithHttp<T1>(this CombinedResult<T1, InnerProfileEntryInterfaceFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryInterfaceFactory, T1, T2, InnerProfileEntryHttpFactory> WithHttp<T1, T2>(this CombinedResult<InnerProfileEntryInterfaceFactory, T1, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryInterfaceFactory, T2, InnerProfileEntryHttpFactory> WithHttp<T1, T2>(this CombinedResult<T1, InnerProfileEntryInterfaceFactory, T2> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryInterfaceFactory, InnerProfileEntryHttpFactory> WithHttp<T1, T2>(this CombinedResult<T1, T2, InnerProfileEntryInterfaceFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryInterfaceFactory, T1, T2, T3, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<InnerProfileEntryInterfaceFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryInterfaceFactory, T2, T3, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<T1, InnerProfileEntryInterfaceFactory, T2, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryInterfaceFactory, T3, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<T1, T2, InnerProfileEntryInterfaceFactory, T3> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryInterfaceFactory, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProfileEntryInterfaceFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProfileEntryInterfaceFactory, T1, T2, T3, T4, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<InnerProfileEntryInterfaceFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProfileEntryInterfaceFactory, T2, T3, T4, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, InnerProfileEntryInterfaceFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProfileEntryInterfaceFactory, T3, T4, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProfileEntryInterfaceFactory, T3, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProfileEntryInterfaceFactory, T4, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProfileEntryInterfaceFactory, T4> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProfileEntryInterfaceFactory, InnerProfileEntryHttpFactory> WithHttp<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProfileEntryInterfaceFactory> combinedResult, Action<Humidifier.CloudExtensions.ProfileEntryTypes.Http> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttp(combinedResult.T5, subFactoryAction).T2);
}
