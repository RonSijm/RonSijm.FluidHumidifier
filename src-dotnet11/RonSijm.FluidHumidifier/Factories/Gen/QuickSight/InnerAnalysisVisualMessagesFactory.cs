// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerAnalysisVisualMessagesFactory(Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.AnalysisTypes.VisualMessages>
{

    internal InnerAnalysisVisualMessageConfigurationFactory NoDataMessageFactory { get; set; }

    protected override Humidifier.QuickSight.AnalysisTypes.VisualMessages Create()
    {
        var visualMessagesResult = CreateVisualMessages();
        factoryAction?.Invoke(visualMessagesResult);

        return visualMessagesResult;
    }

    private Humidifier.QuickSight.AnalysisTypes.VisualMessages CreateVisualMessages()
    {
        var visualMessagesResult = new Humidifier.QuickSight.AnalysisTypes.VisualMessages();

        return visualMessagesResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.AnalysisTypes.VisualMessages result)
    {
        base.CreateChildren(result);

        result.NoDataMessage ??= NoDataMessageFactory?.Build();
    }

} // End Of Class

public static class InnerAnalysisVisualMessagesFactoryExtensions
{
    public static CombinedResult<InnerAnalysisVisualMessagesFactory, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage(this InnerAnalysisVisualMessagesFactory parentFactory, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null)
    {
        parentFactory.NoDataMessageFactory = new InnerAnalysisVisualMessageConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NoDataMessageFactory);
    }

    public static CombinedResult<InnerAnalysisVisualMessagesFactory, T1, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1>(this CombinedResult<InnerAnalysisVisualMessagesFactory, T1> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualMessagesFactory, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1>(this CombinedResult<T1, InnerAnalysisVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisVisualMessagesFactory, T1, T2, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<InnerAnalysisVisualMessagesFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualMessagesFactory, T2, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<T1, InnerAnalysisVisualMessagesFactory, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisVisualMessagesFactory, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<T1, T2, InnerAnalysisVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisVisualMessagesFactory, T1, T2, T3, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<InnerAnalysisVisualMessagesFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualMessagesFactory, T2, T3, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, InnerAnalysisVisualMessagesFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisVisualMessagesFactory, T3, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalysisVisualMessagesFactory, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisVisualMessagesFactory, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalysisVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisVisualMessagesFactory, T1, T2, T3, T4, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<InnerAnalysisVisualMessagesFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualMessagesFactory, T2, T3, T4, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalysisVisualMessagesFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisVisualMessagesFactory, T3, T4, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalysisVisualMessagesFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisVisualMessagesFactory, T4, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalysisVisualMessagesFactory, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalysisVisualMessagesFactory, InnerAnalysisVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalysisVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T5, subFactoryAction).T2);
}
