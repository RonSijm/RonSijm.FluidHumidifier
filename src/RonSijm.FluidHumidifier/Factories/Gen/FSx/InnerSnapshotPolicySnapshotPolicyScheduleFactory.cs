// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class InnerSnapshotPolicySnapshotPolicyScheduleFactory(Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> factoryAction = null) : SubResourceFactory<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule>
{

    internal InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory RetentionPeriodFactory { get; set; }

    protected override Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule Create()
    {
        var snapshotPolicyScheduleResult = CreateSnapshotPolicySchedule();
        factoryAction?.Invoke(snapshotPolicyScheduleResult);

        return snapshotPolicyScheduleResult;
    }

    private Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule CreateSnapshotPolicySchedule()
    {
        var snapshotPolicyScheduleResult = new Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule();

        return snapshotPolicyScheduleResult;
    }
    public override void CreateChildren(Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule result)
    {
        base.CreateChildren(result);

        result.RetentionPeriod ??= RetentionPeriodFactory?.Build();
    }

} // End Of Class

public static class InnerSnapshotPolicySnapshotPolicyScheduleFactoryExtensions
{
    public static CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod(this InnerSnapshotPolicySnapshotPolicyScheduleFactory parentFactory, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null)
    {
        parentFactory.RetentionPeriodFactory = new InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.RetentionPeriodFactory);
    }

    public static CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1>(this CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1>(this CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1, T2, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2>(this CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1, T2> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T2, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2>(this CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T2> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2>(this CombinedResult<T1, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1, T2, T3, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3>(this CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1, T2, T3> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T2, T3, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3>(this CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T2, T3> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T3, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3>(this CombinedResult<T1, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T3> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerSnapshotPolicySnapshotPolicyScheduleFactory, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerSnapshotPolicySnapshotPolicyScheduleFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1, T2, T3, T4, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3, T4>(this CombinedResult<InnerSnapshotPolicySnapshotPolicyScheduleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T2, T3, T4, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3, T4>(this CombinedResult<T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T3, T4, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T3, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T4, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerSnapshotPolicySnapshotPolicyScheduleFactory, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerSnapshotPolicySnapshotPolicyScheduleFactory, InnerSnapshotPolicySnapshotPolicyRetentionPeriodFactory> WithRetentionPeriod<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerSnapshotPolicySnapshotPolicyScheduleFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicyRetentionPeriod> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionPeriod(combinedResult.T5, subFactoryAction).T2);
}
