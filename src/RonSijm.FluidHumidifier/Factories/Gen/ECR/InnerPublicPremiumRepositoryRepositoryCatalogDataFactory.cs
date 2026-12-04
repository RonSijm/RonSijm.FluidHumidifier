// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ECR;

public class InnerPublicPremiumRepositoryRepositoryCatalogDataFactory(Action<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData> factoryAction = null) : SubResourceFactory<Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData>
{

    protected override Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData Create()
    {
        var repositoryCatalogDataResult = CreateRepositoryCatalogData();
        factoryAction?.Invoke(repositoryCatalogDataResult);

        return repositoryCatalogDataResult;
    }

    private Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData CreateRepositoryCatalogData()
    {
        var repositoryCatalogDataResult = new Humidifier.ECR.PublicPremiumRepositoryTypes.RepositoryCatalogData();

        return repositoryCatalogDataResult;
    }

} // End Of Class

public static class InnerPublicPremiumRepositoryRepositoryCatalogDataFactoryExtensions
{
}
