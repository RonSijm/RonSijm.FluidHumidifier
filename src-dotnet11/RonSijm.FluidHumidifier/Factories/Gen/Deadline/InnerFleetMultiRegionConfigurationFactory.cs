// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Deadline;

public class InnerFleetMultiRegionConfigurationFactory(Action<Humidifier.Deadline.FleetTypes.MultiRegionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Deadline.FleetTypes.MultiRegionConfiguration>
{

    internal InnerFleetRegionSelectionConfigurationFactory RegionSelectionFactory { get; set; }

    protected override Humidifier.Deadline.FleetTypes.MultiRegionConfiguration Create()
    {
        var multiRegionConfigurationResult = CreateMultiRegionConfiguration();
        factoryAction?.Invoke(multiRegionConfigurationResult);

        return multiRegionConfigurationResult;
    }

    private Humidifier.Deadline.FleetTypes.MultiRegionConfiguration CreateMultiRegionConfiguration()
    {
        var multiRegionConfigurationResult = new Humidifier.Deadline.FleetTypes.MultiRegionConfiguration();

        return multiRegionConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Deadline.FleetTypes.MultiRegionConfiguration result)
    {
        base.CreateChildren(result);

        result.RegionSelection ??= RegionSelectionFactory?.Build();
    }

} // End Of Class

public static class InnerFleetMultiRegionConfigurationFactoryExtensions
{
    public static CombinedResult<InnerFleetMultiRegionConfigurationFactory, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection(this InnerFleetMultiRegionConfigurationFactory parentFactory, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null)
    {
        parentFactory.RegionSelectionFactory = new InnerFleetRegionSelectionConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.RegionSelectionFactory);
    }

    public static CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1>(this CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithRegionSelection(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1>(this CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithRegionSelection(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1, T2, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2>(this CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory, T2, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2>(this CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory, T2> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFleetMultiRegionConfigurationFactory, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2>(this CombinedResult<T1, T2, InnerFleetMultiRegionConfigurationFactory> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1, T2, T3, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3>(this CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory, T2, T3, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3>(this CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFleetMultiRegionConfigurationFactory, T3, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3>(this CombinedResult<T1, T2, InnerFleetMultiRegionConfigurationFactory, T3> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFleetMultiRegionConfigurationFactory, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFleetMultiRegionConfigurationFactory> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1, T2, T3, T4, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3, T4>(this CombinedResult<InnerFleetMultiRegionConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory, T2, T3, T4, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3, T4>(this CombinedResult<T1, InnerFleetMultiRegionConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFleetMultiRegionConfigurationFactory, T3, T4, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFleetMultiRegionConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFleetMultiRegionConfigurationFactory, T4, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFleetMultiRegionConfigurationFactory, T4> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFleetMultiRegionConfigurationFactory, InnerFleetRegionSelectionConfigurationFactory> WithRegionSelection<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFleetMultiRegionConfigurationFactory> combinedResult, Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRegionSelection(combinedResult.T5, subFactoryAction).T2);
}
