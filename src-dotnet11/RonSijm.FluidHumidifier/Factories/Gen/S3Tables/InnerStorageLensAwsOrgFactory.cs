// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerStorageLensAwsOrgFactory(Action<Humidifier.S3Tables.StorageLensTypes.AwsOrg> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.StorageLensTypes.AwsOrg>
{

    protected override Humidifier.S3Tables.StorageLensTypes.AwsOrg Create()
    {
        var awsOrgResult = CreateAwsOrg();
        factoryAction?.Invoke(awsOrgResult);

        return awsOrgResult;
    }

    private Humidifier.S3Tables.StorageLensTypes.AwsOrg CreateAwsOrg()
    {
        var awsOrgResult = new Humidifier.S3Tables.StorageLensTypes.AwsOrg();

        return awsOrgResult;
    }

} // End Of Class

public static class InnerStorageLensAwsOrgFactoryExtensions
{
}
