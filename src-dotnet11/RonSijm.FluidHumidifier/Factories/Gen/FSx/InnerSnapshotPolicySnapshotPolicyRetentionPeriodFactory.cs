// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory(Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> factoryAction = null) : SubResourceFactory<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod>
{

    protected override Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod Create()
    {
        var snapshotPolicyRetentionPeriodResult = CreateSnapshotPolicyRetentionPeriod();
        factoryAction?.Invoke(snapshotPolicyRetentionPeriodResult);

        return snapshotPolicyRetentionPeriodResult;
    }

    private Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod CreateSnapshotPolicyRetentionPeriod()
    {
        var snapshotPolicyRetentionPeriodResult = new Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod();

        return snapshotPolicyRetentionPeriodResult;
    }

} // End Of Class

public static class InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactoryExtensions
{
}
