// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Glue;

public class InnerCatalogErrorDetailFactory(Action<Humidifier.Glue.CatalogTypes.ErrorDetail> factoryAction = null) : SubResourceFactory<Humidifier.Glue.CatalogTypes.ErrorDetail>
{

    protected override Humidifier.Glue.CatalogTypes.ErrorDetail Create()
    {
        var errorDetailResult = CreateErrorDetail();
        factoryAction?.Invoke(errorDetailResult);

        return errorDetailResult;
    }

    private Humidifier.Glue.CatalogTypes.ErrorDetail CreateErrorDetail()
    {
        var errorDetailResult = new Humidifier.Glue.CatalogTypes.ErrorDetail();

        return errorDetailResult;
    }

} // End Of Class

public static class InnerCatalogErrorDetailFactoryExtensions
{
}
