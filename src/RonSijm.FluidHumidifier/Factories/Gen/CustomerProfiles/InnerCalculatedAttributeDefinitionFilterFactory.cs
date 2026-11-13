// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CustomerProfiles;

public class InnerCalculatedAttributeDefinitionFilterFactory(Action<Humidifier.CustomerProfiles.CalculatedAttributeDefinitionTypes.Filter> factoryAction = null) : SubResourceFactory<Humidifier.CustomerProfiles.CalculatedAttributeDefinitionTypes.Filter>
{

    protected override Humidifier.CustomerProfiles.CalculatedAttributeDefinitionTypes.Filter Create()
    {
        var filterResult = CreateFilter();
        factoryAction?.Invoke(filterResult);

        return filterResult;
    }

    private Humidifier.CustomerProfiles.CalculatedAttributeDefinitionTypes.Filter CreateFilter()
    {
        var filterResult = new Humidifier.CustomerProfiles.CalculatedAttributeDefinitionTypes.Filter();

        return filterResult;
    }

} // End Of Class

public static class InnerCalculatedAttributeDefinitionFilterFactoryExtensions
{
}
