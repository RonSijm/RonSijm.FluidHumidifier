// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53;

public class RecordSetFactory(string resourceName = null, Action<Humidifier.Route53.RecordSet> factoryAction = null) : ResourceFactory<Humidifier.Route53.RecordSet>(resourceName)
{

    internal InnerRecordSetAliasTargetFactory AliasTargetFactory { get; set; }

    internal InnerRecordSetAZAffinityFactory AZAffinityFactory { get; set; }

    internal InnerRecordSetCidrRoutingConfigFactory CidrRoutingConfigFactory { get; set; }

    internal InnerRecordSetGeoLocationFactory GeoLocationFactory { get; set; }

    protected override Humidifier.Route53.RecordSet Create()
    {
        var recordSetResult = CreateRecordSet();
        factoryAction?.Invoke(recordSetResult);

        return recordSetResult;
    }

    private Humidifier.Route53.RecordSet CreateRecordSet()
    {
        var recordSetResult = new Humidifier.Route53.RecordSet
        {
            GivenName = InputResourceName,
        };

        return recordSetResult;
    }
    public override void CreateChildren(Humidifier.Route53.RecordSet result)
    {
        base.CreateChildren(result);

        result.AliasTarget ??= AliasTargetFactory?.Build();
        result.AZAffinity ??= AZAffinityFactory?.Build();
        result.CidrRoutingConfig ??= CidrRoutingConfigFactory?.Build();
        result.GeoLocation ??= GeoLocationFactory?.Build();
    }

} // End Of Class

public static class RecordSetFactoryExtensions
{
    public static CombinedResult<RecordSetFactory, InnerRecordSetAliasTargetFactory> WithAliasTarget(this RecordSetFactory parentFactory, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null)
    {
        parentFactory.AliasTargetFactory = new InnerRecordSetAliasTargetFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AliasTargetFactory);
    }

    public static CombinedResult<RecordSetFactory, InnerRecordSetAZAffinityFactory> WithAZAffinity(this RecordSetFactory parentFactory, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null)
    {
        parentFactory.AZAffinityFactory = new InnerRecordSetAZAffinityFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AZAffinityFactory);
    }

    public static CombinedResult<RecordSetFactory, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig(this RecordSetFactory parentFactory, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null)
    {
        parentFactory.CidrRoutingConfigFactory = new InnerRecordSetCidrRoutingConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CidrRoutingConfigFactory);
    }

    public static CombinedResult<RecordSetFactory, InnerRecordSetGeoLocationFactory> WithGeoLocation(this RecordSetFactory parentFactory, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null)
    {
        parentFactory.GeoLocationFactory = new InnerRecordSetGeoLocationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.GeoLocationFactory);
    }

    public static CombinedResult<RecordSetFactory, T1, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1>(this CombinedResult<RecordSetFactory, T1> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithAliasTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1>(this CombinedResult<T1, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithAliasTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2>(this CombinedResult<RecordSetFactory, T1, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2>(this CombinedResult<T1, RecordSetFactory, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2>(this CombinedResult<T1, T2, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3>(this CombinedResult<RecordSetFactory, T1, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3>(this CombinedResult<T1, RecordSetFactory, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3>(this CombinedResult<T1, T2, RecordSetFactory, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3>(this CombinedResult<T1, T2, T3, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, T4, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3, T4>(this CombinedResult<RecordSetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, T4, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3, T4>(this CombinedResult<T1, RecordSetFactory, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, T4, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, RecordSetFactory, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, T4, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, RecordSetFactory, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, RecordSetFactory, InnerRecordSetAliasTargetFactory> WithAliasTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AliasTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAliasTarget(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1>(this CombinedResult<RecordSetFactory, T1> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, WithAZAffinity(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1>(this CombinedResult<T1, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, WithAZAffinity(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2>(this CombinedResult<RecordSetFactory, T1, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2>(this CombinedResult<T1, RecordSetFactory, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2>(this CombinedResult<T1, T2, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3>(this CombinedResult<RecordSetFactory, T1, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3>(this CombinedResult<T1, RecordSetFactory, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3>(this CombinedResult<T1, T2, RecordSetFactory, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3>(this CombinedResult<T1, T2, T3, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, T4, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3, T4>(this CombinedResult<RecordSetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, T4, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3, T4>(this CombinedResult<T1, RecordSetFactory, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, T4, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3, T4>(this CombinedResult<T1, T2, RecordSetFactory, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, T4, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, RecordSetFactory, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, RecordSetFactory, InnerRecordSetAZAffinityFactory> WithAZAffinity<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.AZAffinity> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAZAffinity(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1>(this CombinedResult<RecordSetFactory, T1> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1>(this CombinedResult<T1, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2>(this CombinedResult<RecordSetFactory, T1, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2>(this CombinedResult<T1, RecordSetFactory, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2>(this CombinedResult<T1, T2, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3>(this CombinedResult<RecordSetFactory, T1, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3>(this CombinedResult<T1, RecordSetFactory, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3>(this CombinedResult<T1, T2, RecordSetFactory, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, T4, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3, T4>(this CombinedResult<RecordSetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, T4, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3, T4>(this CombinedResult<T1, RecordSetFactory, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, T4, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, RecordSetFactory, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, T4, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, RecordSetFactory, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, RecordSetFactory, InnerRecordSetCidrRoutingConfigFactory> WithCidrRoutingConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.CidrRoutingConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRoutingConfig(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1>(this CombinedResult<RecordSetFactory, T1> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, WithGeoLocation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1>(this CombinedResult<T1, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, WithGeoLocation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2>(this CombinedResult<RecordSetFactory, T1, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2>(this CombinedResult<T1, RecordSetFactory, T2> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2>(this CombinedResult<T1, T2, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3>(this CombinedResult<RecordSetFactory, T1, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3>(this CombinedResult<T1, RecordSetFactory, T2, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3>(this CombinedResult<T1, T2, RecordSetFactory, T3> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3>(this CombinedResult<T1, T2, T3, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<RecordSetFactory, T1, T2, T3, T4, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3, T4>(this CombinedResult<RecordSetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RecordSetFactory, T2, T3, T4, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3, T4>(this CombinedResult<T1, RecordSetFactory, T2, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RecordSetFactory, T3, T4, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3, T4>(this CombinedResult<T1, T2, RecordSetFactory, T3, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RecordSetFactory, T4, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, RecordSetFactory, T4> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, RecordSetFactory, InnerRecordSetGeoLocationFactory> WithGeoLocation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, RecordSetFactory> combinedResult, Action<Humidifier.Route53.RecordSetTypes.GeoLocation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithGeoLocation(combinedResult.T5, subFactoryAction).T2);
}
