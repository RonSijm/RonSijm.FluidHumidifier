// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class OrganizationDiscoveryConfigurationFactory(string resourceName = null, Action<Humidifier.APIPortal.OrganizationDiscoveryConfiguration> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.OrganizationDiscoveryConfiguration>(resourceName)
{

    internal InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory DiscoveryFiltersFactory { get; set; }

    protected override Humidifier.APIPortal.OrganizationDiscoveryConfiguration Create()
    {
        var organizationDiscoveryConfigurationResult = CreateOrganizationDiscoveryConfiguration();
        factoryAction?.Invoke(organizationDiscoveryConfigurationResult);

        return organizationDiscoveryConfigurationResult;
    }

    private Humidifier.APIPortal.OrganizationDiscoveryConfiguration CreateOrganizationDiscoveryConfiguration()
    {
        var organizationDiscoveryConfigurationResult = new Humidifier.APIPortal.OrganizationDiscoveryConfiguration
        {
            GivenName = InputResourceName,
        };

        return organizationDiscoveryConfigurationResult;
    }
    public override void CreateChildren(Humidifier.APIPortal.OrganizationDiscoveryConfiguration result)
    {
        base.CreateChildren(result);

        result.DiscoveryFilters ??= DiscoveryFiltersFactory?.Build();
    }

} // End Of Class

public static class OrganizationDiscoveryConfigurationFactoryExtensions
{
    public static CombinedResult<OrganizationDiscoveryConfigurationFactory, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters(this OrganizationDiscoveryConfigurationFactory parentFactory, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null)
    {
        parentFactory.DiscoveryFiltersFactory = new InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DiscoveryFiltersFactory);
    }

    public static CombinedResult<OrganizationDiscoveryConfigurationFactory, T1, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1>(this CombinedResult<OrganizationDiscoveryConfigurationFactory, T1> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OrganizationDiscoveryConfigurationFactory, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1>(this CombinedResult<T1, OrganizationDiscoveryConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<OrganizationDiscoveryConfigurationFactory, T1, T2, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2>(this CombinedResult<OrganizationDiscoveryConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OrganizationDiscoveryConfigurationFactory, T2, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2>(this CombinedResult<T1, OrganizationDiscoveryConfigurationFactory, T2> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, OrganizationDiscoveryConfigurationFactory, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2>(this CombinedResult<T1, T2, OrganizationDiscoveryConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<OrganizationDiscoveryConfigurationFactory, T1, T2, T3, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3>(this CombinedResult<OrganizationDiscoveryConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OrganizationDiscoveryConfigurationFactory, T2, T3, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3>(this CombinedResult<T1, OrganizationDiscoveryConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, OrganizationDiscoveryConfigurationFactory, T3, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3>(this CombinedResult<T1, T2, OrganizationDiscoveryConfigurationFactory, T3> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, OrganizationDiscoveryConfigurationFactory, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3>(this CombinedResult<T1, T2, T3, OrganizationDiscoveryConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<OrganizationDiscoveryConfigurationFactory, T1, T2, T3, T4, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3, T4>(this CombinedResult<OrganizationDiscoveryConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, OrganizationDiscoveryConfigurationFactory, T2, T3, T4, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3, T4>(this CombinedResult<T1, OrganizationDiscoveryConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, OrganizationDiscoveryConfigurationFactory, T3, T4, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, OrganizationDiscoveryConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, OrganizationDiscoveryConfigurationFactory, T4, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, OrganizationDiscoveryConfigurationFactory, T4> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, OrganizationDiscoveryConfigurationFactory, InnerOrganizationDiscoveryConfigurationDiscoveryFiltersFactory> WithDiscoveryFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, OrganizationDiscoveryConfigurationFactory> combinedResult, Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.DiscoveryFilters> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDiscoveryFilters(combinedResult.T5, subFactoryAction).T2);
}
