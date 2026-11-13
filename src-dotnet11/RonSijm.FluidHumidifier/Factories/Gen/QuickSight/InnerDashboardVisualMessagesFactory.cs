// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerDashboardVisualMessagesFactory(Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.DashboardTypes.VisualMessages>
{

    internal InnerDashboardVisualMessageConfigurationFactory NoDataMessageFactory { get; set; }

    protected override Humidifier.QuickSight.DashboardTypes.VisualMessages Create()
    {
        var visualMessagesResult = CreateVisualMessages();
        factoryAction?.Invoke(visualMessagesResult);

        return visualMessagesResult;
    }

    private Humidifier.QuickSight.DashboardTypes.VisualMessages CreateVisualMessages()
    {
        var visualMessagesResult = new Humidifier.QuickSight.DashboardTypes.VisualMessages();

        return visualMessagesResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.DashboardTypes.VisualMessages result)
    {
        base.CreateChildren(result);

        result.NoDataMessage ??= NoDataMessageFactory?.Build();
    }

} // End Of Class

public static class InnerDashboardVisualMessagesFactoryExtensions
{
    public static CombinedResult<InnerDashboardVisualMessagesFactory, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage(this InnerDashboardVisualMessagesFactory parentFactory, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null)
    {
        parentFactory.NoDataMessageFactory = new InnerDashboardVisualMessageConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NoDataMessageFactory);
    }

    public static CombinedResult<InnerDashboardVisualMessagesFactory, T1, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1>(this CombinedResult<InnerDashboardVisualMessagesFactory, T1> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualMessagesFactory, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1>(this CombinedResult<T1, InnerDashboardVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardVisualMessagesFactory, T1, T2, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<InnerDashboardVisualMessagesFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualMessagesFactory, T2, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<T1, InnerDashboardVisualMessagesFactory, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardVisualMessagesFactory, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<T1, T2, InnerDashboardVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardVisualMessagesFactory, T1, T2, T3, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<InnerDashboardVisualMessagesFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualMessagesFactory, T2, T3, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, InnerDashboardVisualMessagesFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardVisualMessagesFactory, T3, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, T2, InnerDashboardVisualMessagesFactory, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardVisualMessagesFactory, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerDashboardVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardVisualMessagesFactory, T1, T2, T3, T4, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<InnerDashboardVisualMessagesFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualMessagesFactory, T2, T3, T4, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, InnerDashboardVisualMessagesFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardVisualMessagesFactory, T3, T4, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerDashboardVisualMessagesFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardVisualMessagesFactory, T4, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerDashboardVisualMessagesFactory, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerDashboardVisualMessagesFactory, InnerDashboardVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerDashboardVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T5, subFactoryAction).T2);
}
