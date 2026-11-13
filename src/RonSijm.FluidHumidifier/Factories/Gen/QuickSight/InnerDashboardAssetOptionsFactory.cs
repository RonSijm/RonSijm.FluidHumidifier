// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerDashboardAssetOptionsFactory(Action<Humidifier.QuickSight.DashboardTypes.AssetOptions> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.DashboardTypes.AssetOptions>
{

    internal InnerDashboardVisualCustomActionDefaultsFactory CustomActionDefaultsFactory { get; set; }

    internal InnerDashboardVisualMessagesFactory VisualMessagesFactory { get; set; }

    protected override Humidifier.QuickSight.DashboardTypes.AssetOptions Create()
    {
        var assetOptionsResult = CreateAssetOptions();
        factoryAction?.Invoke(assetOptionsResult);

        return assetOptionsResult;
    }

    private Humidifier.QuickSight.DashboardTypes.AssetOptions CreateAssetOptions()
    {
        var assetOptionsResult = new Humidifier.QuickSight.DashboardTypes.AssetOptions();

        return assetOptionsResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.DashboardTypes.AssetOptions result)
    {
        base.CreateChildren(result);

        result.CustomActionDefaults ??= CustomActionDefaultsFactory?.Build();
        result.VisualMessages ??= VisualMessagesFactory?.Build();
    }

} // End Of Class

public static class InnerDashboardAssetOptionsFactoryExtensions
{
    public static CombinedResult<InnerDashboardAssetOptionsFactory, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults(this InnerDashboardAssetOptionsFactory parentFactory, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null)
    {
        parentFactory.CustomActionDefaultsFactory = new InnerDashboardVisualCustomActionDefaultsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CustomActionDefaultsFactory);
    }

    public static CombinedResult<InnerDashboardAssetOptionsFactory, InnerDashboardVisualMessagesFactory> WithVisualMessages(this InnerDashboardAssetOptionsFactory parentFactory, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null)
    {
        parentFactory.VisualMessagesFactory = new InnerDashboardVisualMessagesFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.VisualMessagesFactory);
    }

    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2>(this CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3, T4, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3, T4, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3, T4, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory, T4, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerDashboardAssetOptionsFactory, InnerDashboardVisualCustomActionDefaultsFactory> WithCustomActionDefaults<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomActionDefaults(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2>(this CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3, T4, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<InnerDashboardAssetOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3, T4, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, InnerDashboardAssetOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3, T4, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerDashboardAssetOptionsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory, T4, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerDashboardAssetOptionsFactory, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerDashboardAssetOptionsFactory, InnerDashboardVisualMessagesFactory> WithVisualMessages<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerDashboardAssetOptionsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualMessages> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVisualMessages(combinedResult.T5, subFactoryAction).T2);
}
