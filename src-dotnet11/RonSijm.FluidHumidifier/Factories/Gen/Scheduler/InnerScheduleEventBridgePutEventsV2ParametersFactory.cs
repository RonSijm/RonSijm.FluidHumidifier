// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Scheduler;

public class InnerScheduleEventBridgePutEventsV2ParametersFactory(Action<Humidifier.Scheduler.ScheduleTypes.EventBridgePutEventsV2Parameters> factoryAction = null) : SubResourceFactory<Humidifier.Scheduler.ScheduleTypes.EventBridgePutEventsV2Parameters>
{

    protected override Humidifier.Scheduler.ScheduleTypes.EventBridgePutEventsV2Parameters Create()
    {
        var eventBridgePutEventsV2ParametersResult = CreateEventBridgePutEventsV2Parameters();
        factoryAction?.Invoke(eventBridgePutEventsV2ParametersResult);

        return eventBridgePutEventsV2ParametersResult;
    }

    private Humidifier.Scheduler.ScheduleTypes.EventBridgePutEventsV2Parameters CreateEventBridgePutEventsV2Parameters()
    {
        var eventBridgePutEventsV2ParametersResult = new Humidifier.Scheduler.ScheduleTypes.EventBridgePutEventsV2Parameters();

        return eventBridgePutEventsV2ParametersResult;
    }

} // End Of Class

public static class InnerScheduleEventBridgePutEventsV2ParametersFactoryExtensions
{
}
