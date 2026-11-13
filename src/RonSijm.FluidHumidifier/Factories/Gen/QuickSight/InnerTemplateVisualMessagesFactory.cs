// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerTemplateVisualMessagesFactory(Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.TemplateTypes.VisualMessages>
{

    internal InnerTemplateVisualMessageConfigurationFactory NoDataMessageFactory { get; set; }

    protected override Humidifier.QuickSight.TemplateTypes.VisualMessages Create()
    {
        var visualMessagesResult = CreateVisualMessages();
        factoryAction?.Invoke(visualMessagesResult);

        return visualMessagesResult;
    }

    private Humidifier.QuickSight.TemplateTypes.VisualMessages CreateVisualMessages()
    {
        var visualMessagesResult = new Humidifier.QuickSight.TemplateTypes.VisualMessages();

        return visualMessagesResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.TemplateTypes.VisualMessages result)
    {
        base.CreateChildren(result);

        result.NoDataMessage ??= NoDataMessageFactory?.Build();
    }

} // End Of Class

public static class InnerTemplateVisualMessagesFactoryExtensions
{
    public static CombinedResult<InnerTemplateVisualMessagesFactory, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage(this InnerTemplateVisualMessagesFactory parentFactory, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null)
    {
        parentFactory.NoDataMessageFactory = new InnerTemplateVisualMessageConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NoDataMessageFactory);
    }

    public static CombinedResult<InnerTemplateVisualMessagesFactory, T1, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1>(this CombinedResult<InnerTemplateVisualMessagesFactory, T1> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualMessagesFactory, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1>(this CombinedResult<T1, InnerTemplateVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateVisualMessagesFactory, T1, T2, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<InnerTemplateVisualMessagesFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualMessagesFactory, T2, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<T1, InnerTemplateVisualMessagesFactory, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateVisualMessagesFactory, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2>(this CombinedResult<T1, T2, InnerTemplateVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateVisualMessagesFactory, T1, T2, T3, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<InnerTemplateVisualMessagesFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualMessagesFactory, T2, T3, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, InnerTemplateVisualMessagesFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateVisualMessagesFactory, T3, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, T2, InnerTemplateVisualMessagesFactory, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateVisualMessagesFactory, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerTemplateVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateVisualMessagesFactory, T1, T2, T3, T4, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<InnerTemplateVisualMessagesFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualMessagesFactory, T2, T3, T4, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, InnerTemplateVisualMessagesFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateVisualMessagesFactory, T3, T4, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerTemplateVisualMessagesFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateVisualMessagesFactory, T4, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerTemplateVisualMessagesFactory, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerTemplateVisualMessagesFactory, InnerTemplateVisualMessageConfigurationFactory> WithNoDataMessage<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerTemplateVisualMessagesFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoDataMessage(combinedResult.T5, subFactoryAction).T2);
}
