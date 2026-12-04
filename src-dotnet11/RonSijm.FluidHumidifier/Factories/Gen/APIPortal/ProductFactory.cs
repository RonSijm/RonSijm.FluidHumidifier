// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class ProductFactory(string resourceName = null, Action<Humidifier.APIPortal.Product> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.Product>(resourceName)
{

    internal InnerProductApiSelectionConfigurationFactory ApiSelectionConfigurationFactory { get; set; }

    protected override Humidifier.APIPortal.Product Create()
    {
        var productResult = CreateProduct();
        factoryAction?.Invoke(productResult);

        return productResult;
    }

    private Humidifier.APIPortal.Product CreateProduct()
    {
        var productResult = new Humidifier.APIPortal.Product
        {
            GivenName = InputResourceName,
        };

        return productResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.Product result)
    {
        base.CreateChildren(result);

        result.ApiSelectionConfiguration ??= ApiSelectionConfigurationFactory?.Build();
    }

} // End Of Class

public static class ProductFactoryExtensions
{
    public static CombinedResult<ProductFactory, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration(this ProductFactory parentFactory, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null)
    {
        parentFactory.ApiSelectionConfigurationFactory = new InnerProductApiSelectionConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ApiSelectionConfigurationFactory);
    }

    public static CombinedResult<ProductFactory, T1, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1>(this CombinedResult<ProductFactory, T1> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductFactory, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1>(this CombinedResult<T1, ProductFactory> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ProductFactory, T1, T2, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2>(this CombinedResult<ProductFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductFactory, T2, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2>(this CombinedResult<T1, ProductFactory, T2> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductFactory, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2>(this CombinedResult<T1, T2, ProductFactory> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ProductFactory, T1, T2, T3, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3>(this CombinedResult<ProductFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductFactory, T2, T3, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3>(this CombinedResult<T1, ProductFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductFactory, T3, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, ProductFactory, T3> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductFactory, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, ProductFactory> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ProductFactory, T1, T2, T3, T4, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3, T4>(this CombinedResult<ProductFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ProductFactory, T2, T3, T4, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, ProductFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ProductFactory, T3, T4, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, ProductFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ProductFactory, T4, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ProductFactory, T4> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ProductFactory, InnerProductApiSelectionConfigurationFactory> WithApiSelectionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ProductFactory> combinedResult, Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithApiSelectionConfiguration(combinedResult.T5, subFactoryAction).T2);
}
