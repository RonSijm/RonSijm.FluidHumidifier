// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerAnalysisAssetOptionsFactory(Action<Humidifier.QuickSight.AnalysisTypes.AssetOptions> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.AnalysisTypes.AssetOptions>
{

    internal InnerAnalysisVisualCustomActionDefaultsFactory CustomActionDefaultsFactory { get; set; }

    internal InnerAnalysisVisualMessagesFactory VisualMessagesFactory { get; set; }

    protected override Humidifier.QuickSight.AnalysisTypes.AssetOptions Create()
    {
        var assetOptionsResult = CreateAssetOptions();
        factoryAction?.Invoke(assetOptionsResult);

        return assetOptionsResult;
    }

    private Humidifier.QuickSight.AnalysisTypes.AssetOptions CreateAssetOptions()
    {
        var assetOptionsResult = new Humidifier.QuickSight.AnalysisTypes.AssetOptions();

        return assetOptionsResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.AnalysisTypes.AssetOptions result)
    {
        base.CreateChildren(result);

        result.CustomActionDefaults ??= CustomActionDefaultsFactory?.Build();
        result.VisualMessages ??= VisualMessagesFactory?.Build();
    }

} // End Of Class

public static class InnerAnalysisAssetOptionsFactoryExtensions
{
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults(this InnerAnalysisAssetOptionsFactory parentFactory, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null)
    {
        parentFactory.CustomActionDefaultsFactory = new InnerAnalysisVisualCustomActionDefaultsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CustomActionDefaultsFactory);
    }

    public static CombinedResult<InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualMessagesFactory> WithVisualMessages(this InnerAnalysisAssetOptionsFactory parentFactory, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null)
    {
        parentFactory.VisualMessagesFactory = new InnerAnalysisVisualMessagesFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.VisualMessagesFactory);
    }

    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3, T4, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3, T4, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3, T4, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory, T4, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3, T4, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<InnerAnalysisAssetOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3, T4, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalysisAssetOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3, T4, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalysisAssetOptionsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory, T4, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalysisAssetOptionsFactory, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalysisAssetOptionsFactory, InnerAnalysisVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalysisAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T5, subFactoryAction).T2);
}
