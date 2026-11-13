// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerTemplateAssetOptionsFactory(Action<Humidifier.QuickSight.TemplateTypes.AssetOptions> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.TemplateTypes.AssetOptions>
{

    internal InnerTemplateVisualCustomActionDefaultsFactory CustomActionDefaultsFactory { get; set; }

    internal InnerTemplateVisualMessagesFactory VisualMessagesFactory { get; set; }

    protected override Humidifier.QuickSight.TemplateTypes.AssetOptions Create()
    {
        var assetOptionsResult = CreateAssetOptions();
        factoryAction?.Invoke(assetOptionsResult);

        return assetOptionsResult;
    }

    private Humidifier.QuickSight.TemplateTypes.AssetOptions CreateAssetOptions()
    {
        var assetOptionsResult = new Humidifier.QuickSight.TemplateTypes.AssetOptions();

        return assetOptionsResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.TemplateTypes.AssetOptions result)
    {
        base.CreateChildren(result);

        result.CustomActionDefaults ??= CustomActionDefaultsFactory?.Build();
        result.VisualMessages ??= VisualMessagesFactory?.Build();
    }

} // End Of Class

public static class InnerTemplateAssetOptionsFactoryExtensions
{
    public static CombinedResult<InnerTemplateAssetOptionsFactory, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults(this InnerTemplateAssetOptionsFactory parentFactory, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null)
    {
        parentFactory.CustomActionDefaultsFactory = new InnerTemplateVisualCustomActionDefaultsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CustomActionDefaultsFactory);
    }

    public static CombinedResult<InnerTemplateAssetOptionsFactory, InnerTemplateVisualMessagesFactory> WithVisualMessages(this InnerTemplateAssetOptionsFactory parentFactory, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null)
    {
        parentFactory.VisualMessagesFactory = new InnerTemplateVisualMessagesFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.VisualMessagesFactory);
    }

    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3, T4, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3, T4, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3, T4, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory, T4, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerTemplateAssetOptionsFactory, InnerTemplateVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3, T4, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<InnerTemplateAssetOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3, T4, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, InnerTemplateAssetOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3, T4, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerTemplateAssetOptionsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory, T4, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerTemplateAssetOptionsFactory, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerTemplateAssetOptionsFactory, InnerTemplateVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerTemplateAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T5, subFactoryAction).T2);
}
