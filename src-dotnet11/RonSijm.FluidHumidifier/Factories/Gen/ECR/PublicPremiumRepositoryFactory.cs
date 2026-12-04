// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ECR;

public class PublicPremiumRepositoryFactory(string resourceName = null, Action<Humidifier.ECR.PublicPremiumRepository> factoryAction = null) : ResourceFactory<Humidifier.ECR.PublicPremiumRepository>(resourceName)
{

    internal InnerPublicPremiumRepositoryRepositoryCatalogDataFactory RepositoryCatalogDataFactory { get; set; }

    protected override Humidifier.ECR.PublicPremiumRepository Create()
    {
        var publicPremiumRepositoryResult = CreatePublicPremiumRepository();
        factoryAction?.Invoke(publicPremiumRepositoryResult);

        return publicPremiumRepositoryResult;
    }

    private Humidifier.ECR.PublicPremiumRepository CreatePublicPremiumRepository()
    {
        var publicPremiumRepositoryResult = new Humidifier.ECR.PublicPremiumRepository
        {
            GivenName = InputResourceName,
        };

        return publicPremiumRepositoryResult;
    }
    public override void CreateChildren(Humidifier.ECR.PublicPremiumRepository result)
    {
        base.CreateChildren(result);

        result.RepositoryCatalogData ??= RepositoryCatalogDataFactory?.Build();
    }

} // End Of Class

public static class PublicPremiumRepositoryFactoryExtensions
{
    public static CombinedResult<PublicPremiumRepositoryFactory, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData(this PublicPremiumRepositoryFactory parentFactory, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null)
    {
        parentFactory.RepositoryCatalogDataFactory = new InnerPublicPremiumRepositoryRepositoryCatalogDataFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.RepositoryCatalogDataFactory);
    }

    public static CombinedResult<PublicPremiumRepositoryFactory, T1, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1>(this CombinedResult<PublicPremiumRepositoryFactory, T1> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublicPremiumRepositoryFactory, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1>(this CombinedResult<T1, PublicPremiumRepositoryFactory> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PublicPremiumRepositoryFactory, T1, T2, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2>(this CombinedResult<PublicPremiumRepositoryFactory, T1, T2> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublicPremiumRepositoryFactory, T2, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2>(this CombinedResult<T1, PublicPremiumRepositoryFactory, T2> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PublicPremiumRepositoryFactory, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2>(this CombinedResult<T1, T2, PublicPremiumRepositoryFactory> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PublicPremiumRepositoryFactory, T1, T2, T3, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3>(this CombinedResult<PublicPremiumRepositoryFactory, T1, T2, T3> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublicPremiumRepositoryFactory, T2, T3, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3>(this CombinedResult<T1, PublicPremiumRepositoryFactory, T2, T3> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PublicPremiumRepositoryFactory, T3, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3>(this CombinedResult<T1, T2, PublicPremiumRepositoryFactory, T3> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PublicPremiumRepositoryFactory, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3>(this CombinedResult<T1, T2, T3, PublicPremiumRepositoryFactory> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PublicPremiumRepositoryFactory, T1, T2, T3, T4, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3, T4>(this CombinedResult<PublicPremiumRepositoryFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublicPremiumRepositoryFactory, T2, T3, T4, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3, T4>(this CombinedResult<T1, PublicPremiumRepositoryFactory, T2, T3, T4> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PublicPremiumRepositoryFactory, T3, T4, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3, T4>(this CombinedResult<T1, T2, PublicPremiumRepositoryFactory, T3, T4> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PublicPremiumRepositoryFactory, T4, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PublicPremiumRepositoryFactory, T4> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PublicPremiumRepositoryFactory, InnerPublicPremiumRepositoryRepositoryCatalogDataFactory> WithRepositoryCatalogData<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PublicPremiumRepositoryFactory> combinedResult, Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRepositoryCatalogData(combinedResult.T5, subFactoryAction).T2);
}
