// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Scheduler;

public class InnerScheduleEventBridgePutRawEventsParametersFactory(Action<Humidifier.Scheduler.ScheduleTypes.EventBridgePutRawEventsParameters> factoryAction = null) : SubResourceFactory<Humidifier.Scheduler.ScheduleTypes.EventBridgePutRawEventsParameters>
{

    protected override Humidifier.Scheduler.ScheduleTypes.EventBridgePutRawEventsParameters Create()
    {
        var eventBridgePutRawEventsParametersResult = CreateEventBridgePutRawEventsParameters();
        factoryAction?.Invoke(eventBridgePutRawEventsParametersResult);

        return eventBridgePutRawEventsParametersResult;
    }

    private Humidifier.Scheduler.ScheduleTypes.EventBridgePutRawEventsParameters CreateEventBridgePutRawEventsParameters()
    {
        var eventBridgePutRawEventsParametersResult = new Humidifier.Scheduler.ScheduleTypes.EventBridgePutRawEventsParameters();

        return eventBridgePutRawEventsParametersResult;
    }

} // End Of Class

public static class InnerScheduleEventBridgePutRawEventsParametersFactoryExtensions
{
}
