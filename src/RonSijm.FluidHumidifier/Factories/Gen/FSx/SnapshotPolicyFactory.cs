// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class SnapshotPolicyFactory(string resourceName = null, Action<Humidifier.FSx.SnapshotPolicy> factoryAction = null) : ResourceFactory<Humidifier.FSx.SnapshotPolicy>(resourceName)
{

    internal List<InnerSnapshotPolicySnapshotPolicyScheduleFactory> SchedulesFactories { get; set; } = [];

    protected override Humidifier.FSx.SnapshotPolicy Create()
    {
        var snapshotPolicyResult = CreateSnapshotPolicy();
        factoryAction?.Invoke(snapshotPolicyResult);

        return snapshotPolicyResult;
    }

    private Humidifier.FSx.SnapshotPolicy CreateSnapshotPolicy()
    {
        var snapshotPolicyResult = new Humidifier.FSx.SnapshotPolicy
        {
            GivenName = InputResourceName,
        };

        return snapshotPolicyResult;
    }
    public override void CreateChildren(Humidifier.FSx.SnapshotPolicy result)
    {
        base.CreateChildren(result);

        result.Schedules = SchedulesFactories.Any() ? SchedulesFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class SnapshotPolicyFactoryExtensions
{
    public static CombinedResult<SnapshotPolicyFactory, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules(this SnapshotPolicyFactory parentFactory, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null)
    {
        var factory = new InnerSnapshotPolicySnapshotPolicyScheduleFactory(subFactoryAction);
        parentFactory.SchedulesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<SnapshotPolicyFactory, T1, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1>(this CombinedResult<SnapshotPolicyFactory, T1> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, WithSchedules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotPolicyFactory, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1>(this CombinedResult<T1, SnapshotPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, WithSchedules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SnapshotPolicyFactory, T1, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2>(this CombinedResult<SnapshotPolicyFactory, T1, T2> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotPolicyFactory, T2, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2>(this CombinedResult<T1, SnapshotPolicyFactory, T2> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotPolicyFactory, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2>(this CombinedResult<T1, T2, SnapshotPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SnapshotPolicyFactory, T1, T2, T3, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3>(this CombinedResult<SnapshotPolicyFactory, T1, T2, T3> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotPolicyFactory, T2, T3, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3>(this CombinedResult<T1, SnapshotPolicyFactory, T2, T3> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotPolicyFactory, T3, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3>(this CombinedResult<T1, T2, SnapshotPolicyFactory, T3> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapshotPolicyFactory, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3>(this CombinedResult<T1, T2, T3, SnapshotPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SnapshotPolicyFactory, T1, T2, T3, T4, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3, T4>(this CombinedResult<SnapshotPolicyFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotPolicyFactory, T2, T3, T4, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3, T4>(this CombinedResult<T1, SnapshotPolicyFactory, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotPolicyFactory, T3, T4, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3, T4>(this CombinedResult<T1, T2, SnapshotPolicyFactory, T3, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapshotPolicyFactory, T4, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SnapshotPolicyFactory, T4> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SnapshotPolicyFactory, InnerSnapshotPolicySnapshotPolicyScheduleFactory> WithSchedules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SnapshotPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapshotPolicyTypes.SnapshotPolicySchedule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSchedules(combinedResult.T5, subFactoryAction).T2);
}
