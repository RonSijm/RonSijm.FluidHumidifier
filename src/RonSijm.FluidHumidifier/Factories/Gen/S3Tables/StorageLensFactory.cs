// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class StorageLensFactory(string resourceName = null, Action<Humidifier.S3Tables.StorageLens> factoryAction = null) : ResourceFactory<Humidifier.S3Tables.StorageLens>(resourceName)
{

    internal InnerStorageLensStorageLensScopeFactory ExcludeFactory { get; set; }

    internal InnerStorageLensStorageLensScopeFactory IncludeFactory { get; set; }

    internal InnerStorageLensAwsOrgFactory AwsOrgFactory { get; set; }

    internal InnerStorageLensDataExportFactory DataExportFactory { get; set; }

    protected override Humidifier.S3Tables.StorageLens Create()
    {
        var storageLensResult = CreateStorageLens();
        factoryAction?.Invoke(storageLensResult);

        return storageLensResult;
    }

    private Humidifier.S3Tables.StorageLens CreateStorageLens()
    {
        var storageLensResult = new Humidifier.S3Tables.StorageLens
        {
            GivenName = InputResourceName,
        };

        return storageLensResult;
    }
    public override void CreateChildren(Humidifier.S3Tables.StorageLens result)
    {
        base.CreateChildren(result);

        result.Exclude ??= ExcludeFactory?.Build();
        result.Include ??= IncludeFactory?.Build();
        result.AwsOrg ??= AwsOrgFactory?.Build();
        result.DataExport ??= DataExportFactory?.Build();
    }

} // End Of Class

public static class StorageLensFactoryExtensions
{
    public static CombinedResult<StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithExclude(this StorageLensFactory parentFactory, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null)
    {
        parentFactory.ExcludeFactory = new InnerStorageLensStorageLensScopeFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ExcludeFactory);
    }

    public static CombinedResult<StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithInclude(this StorageLensFactory parentFactory, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null)
    {
        parentFactory.IncludeFactory = new InnerStorageLensStorageLensScopeFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.IncludeFactory);
    }

    public static CombinedResult<StorageLensFactory, InnerStorageLensAwsOrgFactory> WithAwsOrg(this StorageLensFactory parentFactory, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null)
    {
        parentFactory.AwsOrgFactory = new InnerStorageLensAwsOrgFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AwsOrgFactory);
    }

    public static CombinedResult<StorageLensFactory, InnerStorageLensDataExportFactory> WithDataExport(this StorageLensFactory parentFactory, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null)
    {
        parentFactory.DataExportFactory = new InnerStorageLensDataExportFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DataExportFactory);
    }

    public static CombinedResult<StorageLensFactory, T1, InnerStorageLensStorageLensScopeFactory> WithExclude<T1>(this CombinedResult<StorageLensFactory, T1> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, WithExclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithExclude<T1>(this CombinedResult<T1, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, WithExclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2>(this CombinedResult<StorageLensFactory, T1, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2>(this CombinedResult<T1, StorageLensFactory, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2>(this CombinedResult<T1, T2, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3>(this CombinedResult<StorageLensFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3>(this CombinedResult<T1, StorageLensFactory, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3>(this CombinedResult<T1, T2, StorageLensFactory, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3>(this CombinedResult<T1, T2, T3, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, T4, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3, T4>(this CombinedResult<StorageLensFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, T4, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3, T4>(this CombinedResult<T1, StorageLensFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, T4, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3, T4>(this CombinedResult<T1, T2, StorageLensFactory, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, T4, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, StorageLensFactory, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithExclude<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithExclude(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, InnerStorageLensStorageLensScopeFactory> WithInclude<T1>(this CombinedResult<StorageLensFactory, T1> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, WithInclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithInclude<T1>(this CombinedResult<T1, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, WithInclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2>(this CombinedResult<StorageLensFactory, T1, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2>(this CombinedResult<T1, StorageLensFactory, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2>(this CombinedResult<T1, T2, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3>(this CombinedResult<StorageLensFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3>(this CombinedResult<T1, StorageLensFactory, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3>(this CombinedResult<T1, T2, StorageLensFactory, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3>(this CombinedResult<T1, T2, T3, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, T4, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3, T4>(this CombinedResult<StorageLensFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, T4, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3, T4>(this CombinedResult<T1, StorageLensFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, T4, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3, T4>(this CombinedResult<T1, T2, StorageLensFactory, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, T4, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, StorageLensFactory, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, StorageLensFactory, InnerStorageLensStorageLensScopeFactory> WithInclude<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInclude(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1>(this CombinedResult<StorageLensFactory, T1> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, WithAwsOrg(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1>(this CombinedResult<T1, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, WithAwsOrg(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2>(this CombinedResult<StorageLensFactory, T1, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2>(this CombinedResult<T1, StorageLensFactory, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2>(this CombinedResult<T1, T2, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3>(this CombinedResult<StorageLensFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3>(this CombinedResult<T1, StorageLensFactory, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3>(this CombinedResult<T1, T2, StorageLensFactory, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3>(this CombinedResult<T1, T2, T3, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, T4, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3, T4>(this CombinedResult<StorageLensFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, T4, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3, T4>(this CombinedResult<T1, StorageLensFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, T4, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3, T4>(this CombinedResult<T1, T2, StorageLensFactory, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, T4, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, StorageLensFactory, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, StorageLensFactory, InnerStorageLensAwsOrgFactory> WithAwsOrg<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsOrg(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, InnerStorageLensDataExportFactory> WithDataExport<T1>(this CombinedResult<StorageLensFactory, T1> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, WithDataExport(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, InnerStorageLensDataExportFactory> WithDataExport<T1>(this CombinedResult<T1, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, WithDataExport(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, InnerStorageLensDataExportFactory> WithDataExport<T1, T2>(this CombinedResult<StorageLensFactory, T1, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, InnerStorageLensDataExportFactory> WithDataExport<T1, T2>(this CombinedResult<T1, StorageLensFactory, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, InnerStorageLensDataExportFactory> WithDataExport<T1, T2>(this CombinedResult<T1, T2, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3>(this CombinedResult<StorageLensFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3>(this CombinedResult<T1, StorageLensFactory, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3>(this CombinedResult<T1, T2, StorageLensFactory, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3>(this CombinedResult<T1, T2, T3, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<StorageLensFactory, T1, T2, T3, T4, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3, T4>(this CombinedResult<StorageLensFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, StorageLensFactory, T2, T3, T4, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3, T4>(this CombinedResult<T1, StorageLensFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, StorageLensFactory, T3, T4, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3, T4>(this CombinedResult<T1, T2, StorageLensFactory, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, StorageLensFactory, T4, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, StorageLensFactory, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, StorageLensFactory, InnerStorageLensDataExportFactory> WithDataExport<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, StorageLensFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.DataExport> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDataExport(combinedResult.T5, subFactoryAction).T2);
}
